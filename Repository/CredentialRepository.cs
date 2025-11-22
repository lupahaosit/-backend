using BookmasterServer.Models.Interfaces;
using Microsoft.EntityFrameworkCore;
using BookmasterServer.Data;

namespace BookmasterServer.Repository
{
    public class CredentialRepository : ICredentialRepository
    {
        private readonly BookmasterServerSQLDBContext _context;

        public CredentialRepository(BookmasterServerSQLDBContext context)
        {
            _context = context;
        }

        public async Task<bool> IsValidAccount(string username, string passwordHash)
        {
            var user = await _context.Users.FirstOrDefaultAsync(user => user.Username.Equals(username));
            
            if (user is null)
                return false;
            
            return user.PasswordHash.Equals(passwordHash);
        }
    }
}