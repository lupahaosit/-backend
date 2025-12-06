namespace BookmasterServer.DTO.Request
{

    public class LoginRequestDto(string username, string password)
    {
        public string username = username?.Trim();
        public string password = password?.Trim();
    }
}