using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BookmasterServer.Services;
using BookmasterServer.Models;

namespace BookmasterServer.Data.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        private readonly IPasswordHasher _passwordHasher;

        public UserConfiguration(IPasswordHasher passwordHasher)
        {
            _passwordHasher = passwordHasher;
        }
        
        public void Configure(EntityTypeBuilder<User> userBuilder)
        {
            userBuilder.ToTable("User").HasKey(x => x.Id);
            userBuilder.Property(x => x.Id).HasColumnName("UserId");
            userBuilder.HasData(new User()
            {
                Email = "admin@bk.ru",
                Id = new Guid("a1b2c3d4-e5f6-7890-1234-567890abcdef"),
                PasswordHash = _passwordHasher.HashPassword("admin312"),
                Username = "admin"
            });
        }
    }    
}

