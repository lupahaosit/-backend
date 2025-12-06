namespace BookmasterServer.DTO.Response
{
    [Serializable]
    public class LoginResponse(string token, string role)
    {
        public string token = token;
        public string role = role;
    }
}
