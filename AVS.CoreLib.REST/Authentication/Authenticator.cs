using System;
using System.Security.Cryptography;
using System.Text;
using AVS.CoreLib.Abstractions.Enums;
#pragma warning disable CS1591
namespace AVS.CoreLib.REST.Authentication
{

    public interface IAuthenticator
    {
        Encoding Encoding { get; set; }
        ApiKeys? Keys { get; }

        string PublicKey { get; }
        string? Password { get; }
        void Switch(ApiKeys keys);

        /// <summary>
        /// sign data an returns signature hash
        /// </summary>
        byte[] Sign(string payload);

        byte[] Sign(string payload, out byte[] bytes);

        string GetSignature(string payload, EncodingType encodingType = EncodingType.Base64);
    }

    

    public class Authenticator<TAlgorithm> : IAuthenticator
        where TAlgorithm : KeyedHashAlgorithm, new()
    {
        private object _lock = new();
        public ApiKeys? Keys { get; protected set; }

        public string Name => Keys?.Name ?? string.Empty;
        public string PublicKey => Keys?.PublicKey ?? string.Empty;
        public string PrivateKey => Keys?.PrivateKey ?? string.Empty;
        public string? Password => Keys?.Password;

        public Encoding Encoding { get; set; } = Encoding.ASCII;
        protected TAlgorithm Encryptor { get; }

        public Authenticator()
        {
            Encryptor = new TAlgorithm();
        }

        public Authenticator(ApiKeys keys)
        {
            Encryptor = new TAlgorithm();
            Switch(keys);
        }
      
        public void Switch(ApiKeys keys)
        {
            if (Keys != null && Keys.Equals(keys))
                return;

            Keys = keys;
            Encryptor.Key = keys.PrivateKey == null 
                ? []
                : Encoding.GetBytes(keys.PrivateKey);
        }

        protected byte[] ComputeHash(byte[] bytes)
        {
            lock (_lock)
            {
                return Encryptor.ComputeHash(bytes);
            }
        }

        public virtual byte[] Sign(string payload)
        {
            var postBytes = Encoding.GetBytes(payload);
            return ComputeHash(postBytes);
        }

        public virtual byte[] Sign(string payload, out byte[] bytes)
        {
            bytes = Encoding.GetBytes(payload);
            return ComputeHash(bytes);
        }

        public string GetSignature(string payload, EncodingType encodingType = EncodingType.Base64)
        {
            var bytes = Sign(payload);
            var signature = encodingType == EncodingType.Base64
                ? Convert.ToBase64String(bytes)
                : Convert.ToHexString(bytes);
            return signature;
        }

        public string GetSignature(string payload, out string encodedPayload, EncodingType encodingType = EncodingType.Base64)
        {
            var bytes = Sign(payload, out var payloadBytes);

            if (encodingType == EncodingType.Base64)
            {
                encodedPayload = Convert.ToBase64String(payloadBytes);
                return Convert.ToBase64String(bytes);
            }
            else
            {
                encodedPayload = Convert.ToHexString(payloadBytes);
                return Convert.ToHexString(bytes);
            }
        }

    }

    public class HMACSHA512Authenticator : Authenticator<HMACSHA512>
    {
        public HMACSHA512Authenticator()
        {
        }
        public HMACSHA512Authenticator(ApiKeys keys) : base(keys)
        {
        }
    }

    public class HMACSHA256Authenticator : Authenticator<HMACSHA256>
    {
        public HMACSHA256Authenticator()
        {
        }
        public HMACSHA256Authenticator(ApiKeys keys) : base(keys)
        {
        }
    }
}

#pragma warning restore CS1591