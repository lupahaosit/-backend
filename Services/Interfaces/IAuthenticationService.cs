using BookmasterServer.Controllers.Request;
using BookmasterServer.Controllers.DTO;

namespace BookmasterServer.Services
{
    public interface IAuthenticationService
    {
        public Task<LoginDto> Login(LoginRequestDto loginRequestDto);
        
    }
}