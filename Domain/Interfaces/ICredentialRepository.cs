namespace BookmasterServer.Models.Interfaces
{
    public interface ICredentialRepository
    {
        Task<bool> IsValidAccount(string email, string passwordHash);
    }
}