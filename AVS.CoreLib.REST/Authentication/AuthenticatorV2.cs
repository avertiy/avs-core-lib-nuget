using System;
using System.Security.Cryptography;
using System.Text;
using AVS.CoreLib.Abstractions.Enums;
#pragma warning disable CS1591
namespace AVS.CoreLib.REST.Authentication
{
    public interface IAuthenticatorV2
    {
        Encoding Encoding { get; }
        string GetSignature(string payload, ApiKeys keys, DigestFormat format = DigestFormat.Base64);
        ApiKeys? GetKeys();
    }

    public class AuthenticatorV2 : IAuthenticatorV2
    {
        private readonly object _lock = new();
        private ApiKeys? _keys;
        protected KeyedHashAlgorithm Encryptor { get; init; }
        public Encoding Encoding { get; init; }

        public AuthenticatorV2(KeyedHashAlgorithm algorithm, Encoding encoding)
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

        protected byte[] Sign(string payload, ApiKeys keys)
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

        protected void Switch(ApiKeys keys)
        {
            if (_keys != null && _keys.Equals(keys))
                return;

            _keys = keys;
            Encryptor.Key = keys.PrivateKey == null
                ? []
                : Encoding.GetBytes(keys.PrivateKey);
        }

        public ApiKeys? GetKeys()
        {
            return _keys;
        }
    }


    public class AuthenticatorV2<TAlgorithm> : AuthenticatorV2
        where TAlgorithm : KeyedHashAlgorithm, new()
    {
        public AuthenticatorV2() : base(new TAlgorithm(), Encoding.ASCII)
        {
        }

        public AuthenticatorV2(Encoding encoding) : base(new TAlgorithm(), encoding)
        {
        }
    }

    public class HMACSHA512AuthenticatorV2 : AuthenticatorV2<HMACSHA512>
    {
        public HMACSHA512AuthenticatorV2()
        {
        }
        public HMACSHA512AuthenticatorV2(Encoding encoding) : base(encoding)
        {
        }
    }

    public class HMACSHA256AuthenticatorV2 : AuthenticatorV2<HMACSHA256>
    {
        public HMACSHA256AuthenticatorV2()
        {
        }
        public HMACSHA256AuthenticatorV2(Encoding encoding) : base(encoding)
        {
        }
    }
}

#pragma warning restore CS1591