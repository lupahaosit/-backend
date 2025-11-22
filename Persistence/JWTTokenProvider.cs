using BookmasterServer.Controllers.Request;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using BookmasterServer.Services;
using System.Security.Claims;
using System.Text;

namespace BookmasterServer.API.Persistence
{
    public class JWTTokenProvider : ITokenProvider
    {
        private IConfiguration _configuration;

        public JWTTokenProvider(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        
        public string GenerateToken(LoginRequestDto loginRequestDto)
        {
            var jwtSettings = _configuration.GetSection("jwtSettings");
            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSettings["Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new Claim[]
            {
                new Claim(ClaimTypes.Name, loginRequestDto.username),
            };
            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}