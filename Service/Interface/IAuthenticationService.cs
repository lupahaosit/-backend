using BookmasterServer.Controllers.Request;
using BookmasterServer.Controllers.DTO;
using BookmasterServer.DTO.Response;

namespace BookmasterServer.Services
{
    public interface IAuthenticationService
    {
        public Task<LoginDto> Login(LoginRequestDto loginRequestDto);
        
    }
}