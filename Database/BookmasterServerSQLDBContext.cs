using BookmasterServer.Database.Configuration;
using BookmasterServer.Model;
using BookmasterServer.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookmasterServer.Database
{
    public class BookmasterServerSQLDBContext : DbContext
    {
        private readonly IConfiguration _configuration;
        private readonly IPasswordHasher _passwordHasher;

        //public BookmasterServerSQLDBContext(DbContextOptions<BookmasterServerSQLDBContext> options) : base(options) { }

        //public BookmasterServerSQLDBContext()
        //{
        //    //Database.EnsureDeleted();
        //    //Database.EnsureCreated();
        //    //Database.Migrate();
        //}

        public BookmasterServerSQLDBContext(IConfiguration configuration, IPasswordHasher passwordHasher)
        {
            _configuration = configuration;
            _passwordHasher = passwordHasher;
            //Database.EnsureDeleted();
            //Database.Migrate();

            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_configuration.GetConnectionString("DockerConnection"))
                .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()))
                .EnableSensitiveDataLogging(); ;
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new UserConfiguration(_passwordHasher));

            //modelBuilder.Entity<BookAuthor>().HasKey(bookAuthor => new { bookAuthor.BookKey, bookAuthor.AuthorKey });

            //modelBuilder.Entity<Book>().Ignore(book => book.Authors);

            //modelBuilder.Entity<Book>().HasMany(book => book.Authors).WithMany(author => author.Books).UsingEntity;

            //modelBuilder.Entity<Book>().HasData(
            //    new Book
            //    {
            //        Title = "Гамлет",
            //        Description = "Классика мировой литературы"
            //    }
            //    );
        }

        public DbSet<Author> Authors { get; set; }

        public DbSet<Book> Books { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<BookCover> BookCovers { get; set; }

        public DbSet<BookSubject> BookSubjects { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Issue> Issues { get; set; }

        public DbSet<Exhibition> Exhibitions { get; set; }
    }
}
