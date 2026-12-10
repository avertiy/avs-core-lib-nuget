#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using AVS.CoreLib.Abstractions.Rest;
using AVS.CoreLib.Dates;
using AVS.CoreLib.Extensions;
using AVS.CoreLib.Extensions.Web;
using AVS.CoreLib.REST.Authentication;
using AVS.CoreLib.REST.Extensions;
using AVS.CoreLib.Utilities;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
namespace AVS.CoreLib.REST.RequestBuilders
{
    public interface IPrivateRequestMessageBuilder : IRequestMessageBuilder
    {
        IAuthenticator Authenticator { get; }
    }

    /// <summary>
    /// represent RequestMessageBuilder to build authenticated (signed) http request messages
    /// if you need unsigned http request messages to consume public api <see cref="PublicRequestMessageBuilder"/>
    /// </summary>
    [DebuggerDisplay("{ToString()}")]
    public class RequestMessageBuilder : IPrivateRequestMessageBuilder
    {
        public bool UseTonce { get; set; }
        public bool OrderQueryStringParameters { get; set; } = true;
        public bool UseMediaTypeApplicationJson { get; set; } = true;
        public IAuthenticator Authenticator { get; }
        //public IApiKeysResolver? ApiKeysResolver { get; set; }

        public RequestMessageBuilder(IAuthenticator authenticator)
        {
            Authenticator = authenticator;
        }

        public HttpRequestMessage Build(IRequest request)
        {
            try
            {
                OnHttpRequestMessageCreating(request);
                var requestMessage = CreateHttpRequestMessage(request);
                //OnHttpRequestMessageCreated(requestMessage);
                return requestMessage;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException("Build HttpRequestMessage failed", ex);
            }
        }

        //protected virtual void SetupApiKeys(IRequest request)
        //{
        //    if (request.AuthType == AuthType.None || ApiKeysResolver == null)
        //        return;

        //    var apiKeys = Authenticator.Keys;

        //    if (apiKeys != null && apiKeys.Match(request.Provider, request.Account, request.AuthKey))
        //        return;

        //    apiKeys = ApiKeysResolver.GetApiKeys(request.Provider, request.AuthKey ?? string.Empty);
        //    Authenticator.Switch(apiKeys);
        //}

        protected virtual void OnHttpRequestMessageCreating(IRequest request)
        {
            if (request.AuthType == AuthType.ApiKey)
                if (UseTonce)
                    request.Query["tonce"] = NonceHelper.GetTonce(serverTime: DateTimeHelper.GetUnixTimestamp());
                else
                    request.Query["nonce"] = NonceHelper.GetNonce().ToString();
        }

        //protected virtual void OnHttpRequestMessageCreated(HttpRequestMessage requestMessage)
        //{
        //}

        protected virtual HttpRequestMessage CreateHttpRequestMessage(IRequest request)
        {
            var url = request.GetFullUrl(OrderQueryStringParameters);
            var httpMethod = new HttpMethod(request.HttpMethod);
            var requestMessage = new HttpRequestMessage(httpMethod, url);

            var queryString = request.Body.Any()
                ? request.Body.ToHttpQueryString(orderByKey: OrderQueryStringParameters)
                : request.Query.ToHttpQueryString(orderByKey: OrderQueryStringParameters);

            if (httpMethod != HttpMethod.Get)
                requestMessage.Content = new StringContent(queryString);

            AddHeaders(requestMessage, request);
            return requestMessage;
        }

        protected void AddHeaders(HttpRequestMessage requestMessage, IRequest request)
        {
            if (UseMediaTypeApplicationJson)
                requestMessage.Headers.AcceptApplicationJsonContent();

            if (request.Headers == null || request.Headers.Count == 0)
                return;

            foreach (var kp in request.Headers)
                requestMessage.Headers.Add(kp.Key, kp.Value);
        }

        protected StringContent GetStringContent(string payload, Encoding encoding, string mediaType = "application/json")

        {
            return new StringContent(payload, encoding, mediaType);
        }


        public override string ToString()
        {
            var typeName = GetType().Name;
            if (Authenticator.Keys != null)
            {
                var keyName = Authenticator.Keys.Name;
                var pubKey = Authenticator.Keys.PublicKey.Truncate(8, TruncateOptions.CutOffTheMiddle);
                return $"{typeName} api keys: {keyName} (PublicKey:{pubKey})";
            }

            return $"{typeName} api keys not set";
        }
    }

    public static class MediaTypes
    {
        public const string APPLICATION_JSON = "application/json";
        public const string FORM_URL_ENCODED = "application/x-www-form-urlencoded";
    }

    public static class HttpRequestMessageExtensions
    {
        /// <summary>
        /// set headers.Accept "application/json"
        /// </summary>
        /// <param name="headers"></param>
        public static void AcceptApplicationJsonContent(this HttpRequestHeaders headers)
        {
            headers.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypes.APPLICATION_JSON));
        }

        /// <summary>
        /// when u use request.Content = new StringContent(queryString) the media type by default is text/plain
        /// here by default media type is application/x-www-form-urlencoded
        /// </summary>
        public static void SetContent(this HttpRequestMessage request, string queryString, string mediaType = MediaTypes.FORM_URL_ENCODED)
        {
            request.Content = new StringContent(queryString, Encoding.UTF8, mediaType);
        }

        public static void SetContentAsFormUrlEncodedContent(this HttpRequestMessage request, IDictionary<string, string> data)
        {
            var formData = new FormUrlEncodedContent(data);
            request.Content = formData;
            request.Content.Headers.ContentType = new MediaTypeHeaderValue(MediaTypes.FORM_URL_ENCODED);
        }
    }
}
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member