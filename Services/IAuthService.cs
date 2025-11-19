using BookmasterServer.Controllers.DTO;
using BookmasterServer.Controllers.Request;
using BookmasterServer.Models;

namespace BookmasterServer.Services
{
    public interface IAuthService
    {
        public AuthResponse? Login(AuthRequest authRequest);

        //public void Logout();

        //public bool IsLoggedIn();
    }
}