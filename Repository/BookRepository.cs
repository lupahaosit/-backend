using BookmasterServer.Data;
using BookmasterServer.Models;
using BookmasterServer.Models.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System.Linq;


namespace BookmasterServer.Repository
{
    public class BookRepository : IBookRepository
    {
        private BookmasterServerSQLDBContext _bookmasterServerSqldbContext;

        public BookRepository(BookmasterServerSQLDBContext bookmasterServerSqldbContext)
        {
            _bookmasterServerSqldbContext = bookmasterServerSqldbContext;
        }

        public async Task<IQueryable<Book>> GetBooksByFilter(BookFilter bookFilter, int pageSize, int page)
        {
            IQueryable<Book> books = _bookmasterServerSqldbContext.Books.Include(book => book.Authors).Include(book => book.BookSubjects);

            var result = books;

            if (!string.IsNullOrEmpty(bookFilter.title))
                result = result.Where(book => book.Title.Contains(bookFilter.title));

            if (!string.IsNullOrEmpty(bookFilter.author))
                result = result.Where(book => book.Authors.Any(author => author.Name.Contains(bookFilter.author)));

            if (!string.IsNullOrEmpty(bookFilter.subject))
                result = result.Where(book => book.BookSubjects.Any(subject => subject.Subject.Contains(bookFilter.subject)));

            return result;
        }

        public async Task<Book?> GetBookByKey(string bookKey)
        {
            IQueryable<Book> books = _bookmasterServerSqldbContext.Books.Include(book => book.Authors).Include(book => book.BookSubjects);

            var result = await books.FirstOrDefaultAsync(book => book.Key == bookKey);

            return result;
        }

        public async Task<IQueryable<BookCover>> GetCoversByBookKey(string bookKey)
        {
            IQueryable<BookCover> bookCovers = _bookmasterServerSqldbContext.BookCovers;

            var result = bookCovers.Where(bookCover => bookCover.BookKey == bookKey);

            return result;
        }
    }
}