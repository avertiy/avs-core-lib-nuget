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
    public record class ApiKeys
    {
        public const string DEFAULT_ACCOUNT_NAME = "main";
        /// <summary>
        /// Use `*` as explicit and safe alternative to null values 
        /// </summary>
        public const string ANY_KEY = "*";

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

        /// <summary>
        /// Match by provider, if account/name are not null will check them as well
        /// </summary>
        public bool Match(string provider, string? account, string? name)
        {
            if (Provider != provider)
                return false;

            if (account != null && Account != account && account != ANY_KEY)
                return false;

            if (name != null && Name != name && name != ANY_KEY)
                return false;

            return true;
        }

        /// <summary>
        /// Match by provider, account and key name
        /// </summary>
        public bool StrictMatch(string provider, string? account, string? name)
        {
            if (Provider != provider)
                return false;

            if (Account != (account ?? DEFAULT_ACCOUNT_NAME))
                return false;

            if (Name != name)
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