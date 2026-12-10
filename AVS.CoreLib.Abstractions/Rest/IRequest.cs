#nullable enable
using System;
using System.Collections.Generic;
using System.Net.Http;
#pragma warning disable CS1591 
namespace AVS.CoreLib.Abstractions.Rest
{
    public interface IRequest
    {
        AuthType AuthType { get; set; }
        string HttpMethod { get; set; }
        string BaseUrl { get; set; }
        string Path { get; set; }
        Dictionary<string, string>? Headers { get; }

        /// <summary>
        /// REST API provider e.g. `Binance` or `ByBit`
        /// </summary>
        string Provider { get; set; }

        /// <summary>
        /// Account / sub account name or id e.g. `main` or `trading-bot-1` etc.
        /// </summary>
        string? Account { get; set; }
        /// <summary>
        /// API Key Name
        /// </summary>
        string? AuthKey { get; set; }

        IParametersCollection Query { get; }
        IParametersCollection Body { get; }

        /// <summary>
        /// Timeout in milliseconds
        /// </summary>
        int Timeout { get; set; }

        /// <summary>
        /// sets the number of delay portions of a rate limiter,
        /// one portion by default is 50ms        
        /// </summary>
        int RateLimit { get; set; }
        int RetryAttempt { get; set; }
        /// <summary>
        /// optional field
        /// </summary>
        string? RequestId { get; set; }

        /// <summary>
        /// A function to run after configuration of the HTTP request (e.g. set last minute headers)
        /// </summary>
        Action<HttpRequestMessage>? OnRequestMessageReady { get; set; }

        int GetRetryDelay();
    }
}

#pragma warning restore CS1591