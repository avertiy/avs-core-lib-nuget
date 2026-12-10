#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json.Serialization;
using AVS.CoreLib.Abstractions.Rest;
using AVS.CoreLib.Extensions.Collections;
using AVS.CoreLib.REST.Authentication;
using AVS.CoreLib.Utilities;
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
namespace AVS.CoreLib.REST.Models
{
    [DebuggerDisplay("RestRequest {ToString()}")]
    public class RestRequest : IRequest
    {
        public AuthType AuthType { get; set; }
        public string HttpMethod { get; set; } = null!;
        public string BaseUrl { get; set; } = null!;
        public string Path { get; set; } = null!;

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, string>? Headers { get; set; }

        /// <summary>
        /// REST API provider e.g. `Binance` or `ByBit`
        /// </summary>
        public string Provider { get; set; } = null!;

        /// <summary>
        /// API Key Name [OPTIONAL] e.g. `read`, `spot`, `main` etc.
        /// </summary>
        public string? AuthKey { get; set; }
        /// <summary>
        /// API Account id [OPTIONAL] e.g. `main` or `trading-bot-1` etc.
        /// </summary>
        public string? Account { get; set; }

        [Obsolete("Use Query/Body instead")]
        public IParametersCollection Data => Query;
        public IParametersCollection Query { get; } = new ParametersCollection();
        public IParametersCollection Body { get; } = new ParametersCollection();


        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int Timeout { get; set; }
        public int RateLimit { get; set; } = 1;

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int RetryAttempt { get; set; }

        /// <summary>
        /// retry delay in milliseconds
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int? RetryDelay { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? RequestId { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Action<HttpRequestMessage>? OnRequestMessageReady { get; set; }

        public int GetRetryDelay()
        {
            if (RetryDelay.HasValue)
                return RetryDelay.Value;

            // Exponential backoff
            return (int)Math.Pow(2, RetryAttempt) * 1000;
        }

        public override string ToString()
        {
            var qs = QueryString.From(Query).ToString();
            var authType = AuthType == AuthType.ApiKey ? "(SIGNED)" : string.Empty;

            
            var attempt = RetryAttempt > 0 ? $" [RETRY #{RetryAttempt}]" : string.Empty;
            var reqId = RequestId == null ? string.Empty : $" Req.Id #{RequestId}";
            var headers = Headers != null && Headers.Count > 0
                ? $" headers:{Headers.ToKeyValueString()}"
                : string.Empty;

            var apiKeyInfo = GetApiKeyInfo();

            return $"{HttpMethod} {BaseUrl}{Path}{qs}{authType}{attempt}{reqId} {apiKeyInfo}{headers}".Trim();
        }

        internal string GetApiKeyInfo()
        {
            var account = Account ?? ApiKeys.DEFAULT_ACCOUNT_NAME;
            var name = AuthKey ?? "default";
            return $"api key:{account}:{name}";
        }
    }
}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member