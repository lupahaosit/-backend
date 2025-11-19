using BookmasterServer.Controllers.DTO;
using BookmasterServer.Controllers.Request;
using BookmasterServer.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace BookmasterServer.Services
{
    public class AuthService : IDisposable, IAuthService
    {
        public AuthService() { }

        public void Dispose() { }

        public AuthResponse? Login(AuthRequest authRequest)
        {
            if (authRequest.username == "admin" && authRequest.password == "admin123")
            {
                var claims = new List<Claim> { new(ClaimTypes.Name, authRequest.username) };

                var jwt = new JwtSecurityToken(
                        issuer: AuthOptions.ISSUER,
                        audience: AuthOptions.AUDIENCE,
                        claims: claims,
                        expires: DateTime.UtcNow.Add(TimeSpan.FromHours(12)),
                        signingCredentials: new SigningCredentials(AuthOptions.GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256));

                var encodedJwt = new JwtSecurityTokenHandler().WriteToken(jwt);

                var response = new AuthResponse(encodedJwt, "librarian");

                return response;
            }

            return null;
        }

        //public void Logout()
        //{

        //}

        //public bool IsLoggedIn()
        //{
        //    return false;
        //}
    }
}