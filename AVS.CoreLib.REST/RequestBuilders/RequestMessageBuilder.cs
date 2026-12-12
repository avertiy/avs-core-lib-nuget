#nullable enable
using System;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using AVS.CoreLib.Abstractions.Rest;
using AVS.CoreLib.Dates;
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
    /// <seealso cref="PublicRequestMessageBuilder"/>
    /// </summary>
    [DebuggerDisplay("{ToString()}")]
    public class RequestMessageBuilder: IPrivateRequestMessageBuilder
    {
        public bool UseTonce { get; set; }
        public bool OrderQueryStringParameters { get; set; } = true;
        public bool UseMediaTypeApplicationJson { get; set; } = true;
        public IAuthenticator Authenticator { get; }
        public IApiKeysResolver? ApiKeysResolver { get; }

        public RequestMessageBuilder(IAuthenticator authenticator)
        {
            Authenticator = authenticator;
        }

        public RequestMessageBuilder(IAuthenticator authenticator, IApiKeysResolver keysResolver)
        {
            Authenticator = authenticator;
            ApiKeysResolver = keysResolver;
        }

        public HttpRequestMessage Build(IRequest request)
        {
            try
            {
                OnHttpRequestMessageCreating(request);
                var message = CreateHttpRequestMessage(request);
                return message;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException("Build HttpRequestMessage failed", ex);
            }
        }

        protected ApiKeys GetApiKeys(IRequest request)
        {
            var keys = Authenticator.GetKeys();

            if (keys == null || !keys.Match(request.Provider, request.Account, request.AuthKey))
                keys = ApiKeysResolver?.GetApiKeys(request.Provider, request.Account, request.AuthKey);

            if (keys == null)
                throw new RestRequestException($"Unable to resolve ApiKeys for {request.Provider} account:{request.Account} key:{request.AuthKey}", request);

            return keys;
        }

        protected virtual void OnHttpRequestMessageCreating(IRequest request)
        {
            if (request.AuthType == AuthType.ApiKey)
                if (UseTonce)
                    request.Query["tonce"] = NonceHelper.GetTonce(serverTime: DateTimeHelper.GetUnixTimestamp());
                else
                    request.Query["nonce"] = NonceHelper.GetNonce().ToString();
        }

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
            var keys = Authenticator.GetKeys();

            if (keys != null)
                return $"{typeName} api key {keys.GetKeyInfo()}";

            return $"{typeName} api keys not set";
        }
    }
}
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member