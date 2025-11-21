namespace BookmasterServer.Controller.Response
{
    [Serializable]
    public class AuthResponse(string token, string role)
    {
        public string token = token;
        public string role = role;
    }
}
