using BookmasterServer.Controller.Request;
using BookmasterServer.Controller.Response;

namespace BookmasterServer.Service
{
    public interface IAuthService
    {
        public AuthResponse? Login(AuthRequest authRequest);

        //public void Logout();

        //public bool IsLoggedIn();
    }
}