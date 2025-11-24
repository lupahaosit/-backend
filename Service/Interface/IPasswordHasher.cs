namespace BookmasterServer.Services
{
    public interface IPasswordHasher
    {
        string HashPassword(string password);
    }
}