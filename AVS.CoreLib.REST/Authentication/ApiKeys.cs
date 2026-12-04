using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
#pragma warning disable CS1591
namespace AVS.CoreLib.REST.Authentication
{
    //TODO rename to ApiCredentials
    /// <summary>
    /// Represents REST API keys 
    /// </summary>
    [DebuggerDisplay("{ToString()}")]
    public class ApiKeys
    {
        /// <summary>
        /// API keys name [optional]
        /// </summary>
        public string? Name { get; init; }

        public string PublicKey { get; init; } = null!;
        public string PrivateKey { get; init; } = null!;
        public string? Password { get; init; } = null!;//optional

        /// <summary>
        /// API provider e.g. Binance, ByBit etc.  
        /// </summary>
        public string Provider { get; init; } = null!;
        
        public override string ToString()
        {
            return $"{nameof(ApiKeys)} {Provider}:{Name} {PublicKey}";
        }

        public override bool Equals(object? obj)
        {
            return obj is ApiKeys other && Equals(other);
        }

        protected bool Equals(ApiKeys other)
        {
            return Name == other.Name && Provider == other.Provider && PublicKey == other.PublicKey && PrivateKey == other.PrivateKey;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name ?? string.Empty, Provider, PublicKey, PrivateKey);
        }
    }

    /// <summary>
    /// Represents configuration section for <see cref="ApiKeys"/>
    /// </summary>
    public class ApiKeysConfiguration : Collection<ApiKeys>
    {
    }
}

#pragma warning restore CS1591