using System;
using System.Diagnostics;
using AVS.CoreLib.Extensions;
#pragma warning disable CS1591
namespace AVS.CoreLib.REST.Authentication
{
    /// <summary>
    /// Represents REST API keys (credentials)
    /// </summary>
    [DebuggerDisplay("{ToString()}")]
    public class ApiKeys
    {
        public const string DEFAULT_ACCOUNT_NAME = "main";

        /// <summary>
        /// API provider e.g. `Binance`, `ByBit` etc.  
        /// </summary>
        public string Provider { get; init; } = null!;

        /// <summary>
        /// Account - user might have several API keys under one account (read-only key, main key etc.),
        /// user might have one main account and few sub-accounts 
        /// </summary>
        public string Account { get; init; } = null!;
        /// <summary>
        /// Key name [optional] allows to distinct api keys under the same account
        /// </summary>
        public string Name { get; init; } = null!;
        
        public string PublicKey { get; init; } = null!;
        public string PrivateKey { get; init; } = null!;
        public string? Password { get; init; }

        
        public override string ToString()
        {
            return $"{nameof(ApiKeys)} {Provider}:{Account}:{Name} {PublicKey}";
        }

        public override bool Equals(object? obj)
        {
            return obj is ApiKeys other && Equals(other);
        }

        protected bool Equals(ApiKeys other)
        {
            return Account == other.Account
                && Name == other.Name
                && Provider == other.Provider
                && PublicKey == other.PublicKey
                && PrivateKey == other.PrivateKey;
        }

        public bool Match(string provider, string? account = null, string? name = null)
        {
            if (Provider != provider)
                return false;

            if (Account != (account ?? DEFAULT_ACCOUNT_NAME))
                return false;

            if (name != null && Name != name)
                return false;

            return true;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name ?? string.Empty, Provider, PublicKey, PrivateKey);
        }

        public string GetKeyInfo()
        {
            var account = Account ?? DEFAULT_ACCOUNT_NAME;
            var name = Name;
            var pubKey = PublicKey.Truncate(8, TruncateOptions.CutOffTheMiddle);
            return $"{account}:{name} pub key: {pubKey}";
        }
    }
}

#pragma warning restore CS1591