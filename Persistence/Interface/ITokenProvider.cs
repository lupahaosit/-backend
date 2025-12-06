using BookmasterServer.DTO.Request;

namespace BookmasterServer.Persistence
{
    public interface ITokenProvider
    {
        string GenerateToken(LoginRequestDto loginRequestDto);
    }
}