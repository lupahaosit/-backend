using BookmasterServer.Data;
using BookmasterServer.Filter;
using BookmasterServer.Model;
using Microsoft.EntityFrameworkCore;

namespace BookmasterServer.Repository
{
    public class BookRepository(BookmasterServerSQLDBContext bookmasterServerContext) : IBookRepository
    {

        private readonly BookmasterServerSQLDBContext _bookmasterServerContext = bookmasterServerContext;

        public async Task<IQueryable<Book>> GetBooksByFilter(BookFilter bookFilter, int pageSize, int page)
        {
            var books = _bookmasterServerContext.Books.Include(book => book.Authors).Include(book => book.BookSubjects).AsQueryable();
            
            if (!string.IsNullOrWhiteSpace(bookFilter.title))
                books = books.Where(book => book.Title.Contains(bookFilter.title));

            if (!string.IsNullOrWhiteSpace(bookFilter.author))
                books = books.Where(book => book.Authors.Any(author => author.Name.Contains(bookFilter.author)));

            if (!string.IsNullOrWhiteSpace(bookFilter.subject))
                books = books.Where(book => book.BookSubjects.Any(subject => subject.Subject.Contains(bookFilter.subject)));

            books = books.OrderBy(book => book.Title);

            return books;
        }

        public async Task<Book?> GetBookById(string id)
        {

            var books = _bookmasterServerContext.Books.Include(book => book.Authors).Include(book => book.BookSubjects).AsQueryable();


            var book = await books.FirstOrDefaultAsync(book => book.Id == id);

            return book;
        }

        public async Task<IQueryable<BookCover>> GetCoversByBookId(string id)
        {

            var bookCovers = _bookmasterServerContext.BookCovers.AsQueryable();
            
            bookCovers = bookCovers.Where(bookCover => bookCover.BookId == id);

            return bookCovers;
        }

        public async Task<IQueryable<Author>> GetAuthorsByBookId(string id)
        {
            var authors = _bookmasterServerContext.Authors.AsQueryable();

            authors = authors.Where(author => author.Books.Any(book => book.Id == id));

            return authors;
        }
    }
}