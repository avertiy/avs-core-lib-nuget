using System;
using System.Net;
using AVS.CoreLib.Abstractions.Rest;
using AVS.CoreLib.Extensions.Web;
using AVS.CoreLib.REST.Authentication;
using AVS.CoreLib.REST.Extensions;
using AVS.CoreLib.REST.Helpers;
#pragma warning disable CS1591
namespace AVS.CoreLib.REST.RequestBuilders
{
    /// <summary>
    /// Build <see cref="HttpWebRequest"/> by <seealso cref="IRequest"/> specification
    /// if endpoint is private (require the request to be signed) uses <see cref="IAuthenticator"/> to sign the request 
    /// </summary>
    public interface IHttpRequestBuilder
    {
        /// <summary>
        /// 
        /// </summary>
        HttpWebRequest Build(IRequest request);
        /// <summary>
        /// 
        /// </summary>
        void SwitchKeys(ApiKeys keys);
    }

    /// <summary>
    /// build <see cref="HttpWebRequest"/> for public/private endpoints by <see cref="IRequest"/> specification
    /// </summary>
    public class HttpRequestBuilder : IHttpRequestBuilder
    {
        public IAuthenticator Authenticator { get; protected set; }
        public IApiKeysResolver? ApiKeysResolver { get; set; }

        /// <summary>
        /// Gets or sets the proxy information of the <see cref="HttpWebRequest"/>
        /// </summary>
        public IWebProxy? Proxy { get; set; }
        public bool AddCommandToRequestData { get; set; }
        public bool UseTonce { get; set; }
        public bool OrderQueryStringParameters { get; set; }

        public HttpRequestBuilder(IAuthenticator authenticator)
        {
            Authenticator = authenticator;
        }

        public HttpRequestBuilder(IAuthenticator authenticator, IApiKeysResolver keysResolver)
        {
            Authenticator = authenticator;
            ApiKeysResolver = keysResolver;
        }

        public HttpWebRequest Build(IRequest request)
        {
            try
            {
                return CreateHttpRequest(request);
            }
            catch (Exception ex)
            {
                throw new Exception("Constructing HttpWebRequest failed", ex);
            }
        }

        public void SwitchKeys(ApiKeys keys)
        {
            Authenticator.Switch(keys);
        }

        protected virtual HttpWebRequest CreateHttpRequest(IRequest request)
        {
            OnRequestCreating(request);
            var url = request.GetFullUrl(OrderQueryStringParameters);
            var httpRequest = WebRequestHelper.ConstructHttpWebRequest(request.HttpMethod, url, Proxy);
            OnRequestCreated(httpRequest, request);
            return httpRequest;
        }

        protected virtual void OnRequestCreating(IRequest request)
        {
        }

        /// <summary>
        /// private endpoints require request headers to be provided
        /// by default sets Headers["Key"] = public_key; Headers["Sign"] = signature
        /// </summary>
        protected virtual void OnRequestCreated(HttpWebRequest httpRequest, IRequest request)
        {
            switch (request.AuthType)
            {
                case AuthType.ApiKey:
                    {
                        if (Authenticator == null)
                            throw new Exception("Authenticator must be initialized");

                        var qs = request.Query.ToHttpQueryString() ?? string.Empty;

                        var keys = GetApiKeys(request);
                        var signature = Authenticator.GetSignature(qs, keys, DigestFormat.Base64);
                        httpRequest.Headers["Key"] = keys.PublicKey;
                        httpRequest.Headers["Sign"] = signature;
                        //work around for stupid .net protocol violation check
                        httpRequest.Method = "POST";

                        var bytes = Authenticator.Encoding.GetBytes(qs);
                        httpRequest.WriteBytes(bytes);
                        httpRequest.Method = request.HttpMethod;
                        break;
                    }
                default:
                    if (httpRequest.Method != "GET")
                    {
                        var qs = request.Body.ToHttpQueryString() ?? string.Empty;
                        var bytes = Authenticator.Encoding.GetBytes(qs);
                        httpRequest.WriteBytes(bytes);
                    }
                    break;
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
    }

    public class HttpRequestBuilder<TAuthenticator> : IHttpRequestBuilder
        where TAuthenticator : IAuthenticator
    {
        public TAuthenticator Authenticator { get; }
        public IApiKeysResolver? ApiKeysResolver { get; set; }

        /// <summary>
        /// Gets or sets the proxy information of the <see cref="HttpWebRequest"/>
        /// </summary>
        public IWebProxy Proxy { get; set; }
        public bool OrderQueryStringParameters { get; set; }
        public string ContentType { get; set; } = "application/x-www-form-urlencoded";

        public HttpRequestBuilder(TAuthenticator authenticator)
        {
            Authenticator = authenticator;
        }

        public HttpWebRequest Build(IRequest input)
        {
            try
            {
                return CreateRequest(input);
            }
            catch (Exception ex)
            {
                throw new Exception($"Constructing HttpWebRequest failed [input: {input}]", ex);
            }

        }

        /// <summary>
        /// 
        /// </summary>
        public void SwitchKeys(ApiKeys keys)
        {
            Authenticator.Switch(keys);
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual HttpWebRequest CreateRequest(IRequest input)
        {
            OnRequestCreating(input);
            var httpRequest = CreateHttpWebRequest(input, OrderQueryStringParameters, Proxy, ContentType);
            OnRequestCreated(httpRequest, input);
            return httpRequest;
        }

        protected virtual void OnRequestCreating(IRequest input)
        {
        }

        /// <summary>
        /// write bytes (payload) if method is not GET i.e. POST/PUT etc.  
        /// </summary>
        protected virtual void OnRequestCreated(HttpWebRequest httpRequest, IRequest input)
        {
            switch (httpRequest.Method)
            {
                case "GET":
                    {
                        // do nothing, payload is already in query string 
                        break;
                    }
                default:
                    {
                        var bytes = Authenticator.Encoding.GetBytes(input.Body.ToHttpQueryString());
                        httpRequest.WriteBytes(bytes);
                        break;
                    }
            }
        }

        protected static HttpWebRequest CreateHttpWebRequest(IRequest input, bool orderQueryStringParameters, IWebProxy proxy, string contentType)
        {
            var url = input.GetFullUrl(orderQueryStringParameters);
            return WebRequestHelper.ConstructHttpWebRequest(input.HttpMethod, url, proxy, contentType);
        }
    }
}

#pragma warning restore CS1591