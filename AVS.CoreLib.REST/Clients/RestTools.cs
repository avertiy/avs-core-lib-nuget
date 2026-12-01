#nullable enable
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using AVS.CoreLib.Abstractions.Rest;
using AVS.CoreLib.Collections;
using AVS.CoreLib.REST.Authentication;
using AVS.CoreLib.REST.Helpers;
using AVS.CoreLib.REST.Models;
using AVS.CoreLib.REST.RequestBuilders;
using AVS.CoreLib.Utilities;
using Microsoft.Extensions.Logging;

namespace AVS.CoreLib.REST.Clients
{
    public interface IRestTools
    {
        string Source { get; set; }
        string HttpClientName { get; set; }
        string? LastRequestUrl { get; }
        Task<RestResponse> SendRequest(IRequest request, CancellationToken ct = default);
        Task<RestResponse> SendRequestWithRetry(IRequest request, Func<RestResponse, bool> predicate, int retryCount = 3, CancellationToken ct = default);
    }

    /// <summary>
    /// RestTools based on HttpClient which is recommended instead of HttpWebRequest in .NET Core/.NET 5+
    /// </summary>
    public class RestTools : IRestTools
    {
        private readonly IRequestMessageBuilder _requestMessageBuilder;
        private readonly IHttpClientFactory _httpClientFactory;
        protected ILogger Logger { get; }
        protected IRateLimiter RateLimiter { get; }
        public string Source { get; set; } = nameof(RestTools);
        
        public string HttpClientName { get; set; } = "DefaultHttpClient";
        public string? LastRequestUrl { get; private set; }
        /// <summary>
        /// Default retry attempts to overcome 422 error
        /// some apis might return 422 error, we can make a few attempts to do the request
        /// </summary>
        public int RetryAttempts { get; set; } = 2;

        public RestTools(IRequestMessageBuilder requestMessageBuilder, IHttpClientFactory httpClientFactory, IRateLimiter rateLimiter, ILogger logger)
        {
            _requestMessageBuilder = requestMessageBuilder;
            _httpClientFactory = httpClientFactory;
            RateLimiter = rateLimiter;
            Logger = logger;
        }

        public async Task<RestResponse> SendRequestWithRetry(IRequest request, Func<RestResponse, bool> predicate, int retryCount = 3, CancellationToken ct = default)
        {
            using var locker = await Locker.CreateAsync(millisecondsTimeout: 1000);
            try
            {
                RestResponse response;
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);

                if (request.Timeout > 0)
                    cts.CancelAfter(request.Timeout);

                Logger.LogInformation("Sending.. {request}", request);

                do
                {
                    response = await SendRequestInternal(request, cts.Token);

                    if (!predicate(response))
                        break;

                    // request builders will handle retry attempt by increasing recvWindow and re-loading timestamp offset
                    request.RetryAttempt++;
                    Logger.LogInformation("Sending.. {request} (RETRY #{retryAttempt} due to {error})", request, request.RetryAttempt, response.Error);
                    
                    var delay = request.GetRetryDelay(); 
                    await Task.Delay(delay, cts.Token);

                } while (request.RetryAttempt < retryCount);

                Logger.LogInformation("Received response => {response}", response);
                return response;
            }
            catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
            {
                Logger.LogError(ex, $"{nameof(SendRequestWithRetry)}: the request timed out.");
                return RestResponse.Timeout(Source);
                //throw new TimeoutException("The request timed out.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"{nameof(SendRequestWithRetry)} failed");
                throw;
            }
        }
        
        public async Task<RestResponse> SendRequest(IRequest request, CancellationToken ct = default)
        {
            using var locker = await Locker.CreateAsync(millisecondsTimeout: request.Timeout > 0 ? request.Timeout : 1000);
            try
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);

                if (request.Timeout > 0)
                    cts.CancelAfter(request.Timeout);

                Logger.LogInformation("Sending.. {request}", request);

                var response = await SendRequestInternal(request, cts.Token);

                Logger.LogInformation("Received response => {response}", response);
                return response;
            }
            catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
            {
                Logger.LogError(ex, $"{nameof(SendRequest)}: the request timed out.");
                return RestResponse.Timeout(Source);
                //throw new TimeoutException("The request timed out.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"{nameof(SendRequest)} failed");
                throw;
            }
        }

        protected async Task<RestResponse> SendRequestInternal(IRequest request, CancellationToken ct)
        {
            var client = _httpClientFactory.CreateClient(HttpClientName); // no need to dispose HttpClient, it is managed by IHttpClientFactory

            // 1. rate limit
            await RateLimiter.Execute(HttpClientName, request.RateLimit, ct);

            // 2. prepare http request message
            using var requestMessage = BuildHttpRequestMessage(request);
            
            // 3. send request
            var responseMessage = await SendAsync(client, requestMessage, RetryAttempts, ct);

            // 4. prepare response
            var response = await PrepareResponse(request, responseMessage);
            return response;
        }

        protected virtual async ValueTask<RestResponse> PrepareResponse(IRequest request, HttpResponseMessage responseMessage)
        {
            // 1. adjust rate limit by status code
            AdjustRateLimit(responseMessage);

            // 2. get content and/or error 
            var (content, error) = await GetContentAndError(responseMessage);

            var response = new RestResponse(responseMessage.StatusCode, Source)
            {
                Request = request,
                Content = content,
                Error = error,
                StatusCode = responseMessage.StatusCode,
                Headers = new MultiDictionary<string, string>()
            };

            foreach (var header in responseMessage.Headers)
            {
                response.Headers.Add(header.Key, header.Value.ToArray());
            }

            OnResponseReady(response);
            return response;
        }

        protected virtual void AdjustRateLimit(HttpResponseMessage response)
        {
            RateLimiter.Adjust(response.StatusCode);
        }

        /// <summary>
        /// read content and error text from the response message
        /// </summary>
        protected static async ValueTask<(string content, string? error)> GetContentAndError(HttpResponseMessage responseMessage)
        {
            var content = await responseMessage.Content.ReadAsStringAsync();
            string? error;

            // verify 429 status code
            if (responseMessage.IsSuccessStatusCode)
            {
                return ResponseHelper.ContainsError(content, out error)
                    ? (content ?? string.Empty, error)
                    : (content ?? string.Empty, null);
            }

            if (string.IsNullOrEmpty(content))
            {
                error = responseMessage.ReasonPhrase == responseMessage.StatusCode.ToString()
                    ? responseMessage.ReasonPhrase
                    : $"{responseMessage.StatusCode} - {responseMessage.ReasonPhrase}";

                return (string.Empty, error);
            }

            var errorDetails = content.Trim();

            if (errorDetails.StartsWith("<!DOCTYPE HTML"))
                errorDetails = ExtractTextFromHtml(errorDetails);

            error = string.IsNullOrEmpty(responseMessage.ReasonPhrase)
                ? $"{responseMessage.StatusCode} - {errorDetails}"
                : $"{responseMessage.ReasonPhrase} - {errorDetails}";

            return (content, error);
        }

        private static string ExtractTextFromHtml(string html)
        {
            var text = Regex.Replace(html, "<[^>]+>", " ");
            //text = WebUtility.HtmlDecode(text);

            return Regex.Replace(text, @"\s+", " ").Trim();
        }

        protected virtual void OnResponseReady(RestResponse response)
        {
            if (response.Error != null)
                return;

            if (string.IsNullOrEmpty(response.Content))
                return;

            var re = new Regex("(error|err-msg|error-message)\"?:\"?(?<error>.+?)\"", RegexOptions.IgnoreCase);
            var match = re.Match(response.Content);

            if (match.Success)
                response.Error = match.Groups["error"].Value;
        }

        protected virtual bool IsSuccess(HttpResponseMessage responseMessage, out string? error)
        {
            error = responseMessage.ReasonPhrase;
            if (responseMessage.StatusCode == HttpStatusCode.TooManyRequests)
            {
                if (string.IsNullOrEmpty(error))
                    error = $"{HttpStatusCode.TooManyRequests} - too many requests";

                return false;
            }

            return responseMessage.IsSuccessStatusCode;
        }

        protected HttpRequestMessage BuildHttpRequestMessage(IRequest request)
        {
            var requestMessage = _requestMessageBuilder.Build(request);
            request.OnRequestMessageReady?.Invoke(requestMessage);
            return requestMessage;
        }

        protected async Task<HttpResponseMessage> SendAsync(HttpClient client, HttpRequestMessage request, int attempts, CancellationToken ct)
        {
            LastRequestUrl = request.RequestUri?.ToString();

            var attempt = 0;
            start:
            var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);

            if (response.StatusCode == HttpStatusCode.UnprocessableEntity && attempt < attempts)
            {
                attempt++;
                goto start;
            }

            return response;
        }

        protected IAuthenticator? GetAuthenticator()
        {
            if (_requestMessageBuilder is IPrivateRequestMessageBuilder privateBuilder)
                return privateBuilder.Authenticator;
            return null;
        }
    }
}


//public struct Retry
//{
//    public int RetryCount;
//    public Func<RestResponse, bool> Predicate;
//    public int Delay;

//    public Retry(Func<RestResponse, bool> predicate, int retryCount = 3, int delay = 0)
//    {
//        RetryCount = retryCount;
//        Predicate = predicate;
//        Delay = delay;
//    }

//    public static Retry When(Func<RestResponse, bool> predicate, int retryCount = 3, int delay = 0)
//    {
//        return new Retry(predicate, retryCount, delay);
//    }
//}
