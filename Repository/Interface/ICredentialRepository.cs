namespace BookmasterServer.Repository
{
    public interface ICredentialRepository
    {
        Task<bool> IsValidAccount(string email, string passwordHash);
    }
}