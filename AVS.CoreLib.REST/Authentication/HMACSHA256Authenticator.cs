using System.Security.Cryptography;
using System.Text;
#pragma warning disable CS1591
namespace AVS.CoreLib.REST.Authentication
{
    public class HMACSHA256Authenticator : Authenticator<HMACSHA256>
    {
        public HMACSHA256Authenticator()
        {
        }
        public HMACSHA256Authenticator(Encoding encoding) : base(encoding)
        {
        }
    }
}

#pragma warning restore CS1591