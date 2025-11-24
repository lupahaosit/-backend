using BookmasterServer.Controllers.Request;

namespace BookmasterServer.Services
{
    public interface ITokenProvider
    {
        string GenerateToken(LoginRequestDto loginRequestDto);
    }
}