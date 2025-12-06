using BookmasterServer.DTO.Request;
using BookmasterServer.DTO.Response;

namespace BookmasterServer.Service
{
    public interface IAuthenticationService
    {
        public Task<LoginResponse> Login(LoginRequestDto loginRequestDto);

    }
}