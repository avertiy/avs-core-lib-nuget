using System.Security.Cryptography;
using System.Text;
#pragma warning disable CS1591
namespace AVS.CoreLib.REST.Authentication
{
    public class HMACSHA512Authenticator : Authenticator<HMACSHA512>
    {
        public HMACSHA512Authenticator()
        {
        }
        public HMACSHA512Authenticator(Encoding encoding) : base(encoding)
        {
        }
    }
}

#pragma warning restore CS1591