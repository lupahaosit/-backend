using BookmasterServer.DTO.Request;
using BookmasterServer.DTO.Response;

namespace BookmasterServer.Service
{
    public interface IAuthService
    {
        public AuthResponse? Login(AuthRequest authRequest);

        //public void Logout();

        //public bool IsLoggedIn();
    }
}