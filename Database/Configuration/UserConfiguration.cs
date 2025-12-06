using BookmasterServer.Model;
using BookmasterServer.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookmasterServer.Database.Configuration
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
            userBuilder.ToTable("User").HasKey(user => user.Id);
            userBuilder.Property(user => user.Id).HasColumnName("UserId");
            userBuilder.HasData(new User()
            {
                //Id = new Guid("a1b2c3d4-e5f6-7890-1234-567890abcdef"),
                Username = "admin",
                Email = "admin@bk.ru",
                PasswordHash = _passwordHasher.HashPassword("admin123")
            });
        }
    }
}

