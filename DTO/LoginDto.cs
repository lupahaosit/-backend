namespace BookmasterServer.DTO.Response
{
    [Serializable]
    public class LoginDto(string token, string role)
    {
        public string token = token;
        public string role = role;
    }
}
