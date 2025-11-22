using BookmasterServer.Models;

namespace BookmasterServer.Controllers.DTO
{
    [Serializable]
    public class LoginDto(string token, string role)
    {
        public string token = token;
        public string role = role;
    }
}
