namespace BookmasterServer.Controller.Request
{

    public class AuthRequest(string? username, string? password)
    {
        public readonly string username = username?.Trim() ?? string.Empty;
        public readonly string password = password?.Trim() ?? string.Empty;
    }
}