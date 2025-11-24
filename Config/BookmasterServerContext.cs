using BookmasterServer.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace BookmasterServer.Data
{
    public class BookmasterServerContext : DbContext
    {
        public BookmasterServerContext(DbContextOptions<BookmasterServerContext> options) : base(options)
        {
            //Database.EnsureDeleted();
            Database.EnsureCreated();
            //Database.Migrate();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }

        public DbSet<BookCover> BookCovers { get; set; }

        public DbSet<BookSubject> BookSubjects { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Issue> Issues { get; set; }
    }
}
