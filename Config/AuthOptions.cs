using BookmasterServer.Config;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace BookmasterServer.Data
{
    static class AuthOptions
    {
        public const string ISSUER = "BookmasterServer";

        public const string AUDIENCE = "BookmasterClient";

        public static SymmetricSecurityKey GetSymmetricSecurityKey() =>
            new(Encoding.UTF8.GetBytes(Secrets.AuthKey));
    }
}
