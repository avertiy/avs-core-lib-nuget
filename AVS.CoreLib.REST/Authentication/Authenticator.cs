using System;
using System.Security.Cryptography;
using System.Text;
using AVS.CoreLib.Abstractions.Rest;
#pragma warning disable CS1591
namespace AVS.CoreLib.REST.Authentication
{
    public interface IAuthenticator
    {
        Encoding Encoding { get; }
        string GetSignature(string payload, ApiKeys keys, DigestFormat format = DigestFormat.Base64);
        ApiKeys? GetKeys();
        void Switch(ApiKeys keys);
    }

    public class Authenticator : IAuthenticator
    {
        private readonly object _lock = new();
        private ApiKeys? _keys;
        protected KeyedHashAlgorithm Encryptor { get; init; }
        public Encoding Encoding { get; init; }

        public Authenticator(KeyedHashAlgorithm algorithm, Encoding encoding)
        {
            Encryptor = algorithm;
            Encoding = encoding;// ?? Encoding.ASCII;
        }

        public string GetSignature(string payload, ApiKeys keys, DigestFormat format = DigestFormat.Base64)
        {
            var bytes = Sign(payload, keys);

            var signature = format == DigestFormat.Base64
                ? Convert.ToBase64String(bytes)
                : Convert.ToHexString(bytes);

            return signature;
        }

        protected virtual byte[] Sign(string payload, ApiKeys keys)
        {
            var encodedBytes = Encoding.GetBytes(payload);
            return ComputeHash(encodedBytes, keys);
        }

        protected byte[] ComputeHash(byte[] bytes, ApiKeys keys)
        {
            lock (_lock)
            {
                Switch(keys);
                return Encryptor.ComputeHash(bytes);
            }
        }

        public virtual void Switch(ApiKeys key)
        {
            if (_keys != null && _keys.Match(key.Provider, key.Account, key.Name))
                return;

            _keys = key;
            Encryptor.Key = key.PrivateKey == null
                ? []
                : Encoding.GetBytes(key.PrivateKey);
        }

        public ApiKeys? GetKeys()
        {
            return _keys;
        }
    }


    public class Authenticator<TAlgorithm> : Authenticator
        where TAlgorithm : KeyedHashAlgorithm, new()
    {
        public Authenticator() : base(new TAlgorithm(), Encoding.ASCII)
        {
        }

        public Authenticator(Encoding encoding) : base(new TAlgorithm(), encoding)
        {
        }
    }
}

#pragma warning restore CS1591