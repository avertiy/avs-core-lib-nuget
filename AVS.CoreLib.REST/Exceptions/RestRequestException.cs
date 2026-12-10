#nullable enable
using System;
using System.Diagnostics;
using AVS.CoreLib.Abstractions.Rest;
using AVS.CoreLib.REST.Models;

namespace AVS.CoreLib.REST
{
    /// <summary>
    /// Specific exception that describes errors associated with <see cref="RestRequest"/>  
    /// </summary>
    [DebuggerDisplay("RestRequestException {Message} [{Request.ToString()}]")]
    public class RestRequestException : Exception
    {
        /// <summary>
        /// Current request object
        /// </summary>
        public IRequest Request { get; init; }

        /// <summary>
        /// Initializes a new instance of RestRequestException
        /// </summary>
        public RestRequestException(string message, IRequest request)
        {
            Request = request;
        }


    }
}