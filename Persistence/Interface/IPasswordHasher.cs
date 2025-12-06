namespace BookmasterServer.Persistence
{
    public interface IPasswordHasher
    {
        string HashPassword(string password);
    }
}