using BookmasterServer.Models;
using System.Drawing.Printing;

namespace BookmasterServer.Controllers.Request
{

    public class LoginRequestDto(string username, string password)
    {
        public string username = username?.Trim();
        public string password = password?.Trim();
    }
}