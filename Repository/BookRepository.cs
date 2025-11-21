using BookmasterServer.Data;
using BookmasterServer.Model;
using BookmasterServer.Model.Interface;
using Microsoft.EntityFrameworkCore;


namespace BookmasterServer.Repository
{
    public class BookRepository(BookmasterServerContext bookmasterServerContext) : IBookRepository
    {
        private readonly BookmasterServerContext _bookmasterServerContext = bookmasterServerContext;

        public async Task<IQueryable<Book>> GetBooksByFilter(BookFilter bookFilter, int pageSize, int page)
        {
            var books = _bookmasterServerContext.Books.Include(book => book.Authors).Include(book => book.BookSubjects).AsQueryable().AsNoTracking();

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
            var books = _bookmasterServerContext.Books.Include(book => book.Authors).Include(book => book.BookSubjects).AsQueryable().AsNoTracking();

            var book = await books.FirstOrDefaultAsync(book => book.Id == id);

            return book;
        }

        public async Task<IQueryable<BookCover>> GetCoversByBookId(string id)
        {
            var bookCovers = _bookmasterServerContext.BookCovers.AsQueryable().AsNoTracking();

            bookCovers = bookCovers.Where(bookCover => bookCover.Id == id);

            return bookCovers;
        }

        public async Task<IQueryable<Author>> GetAuthorsByBookId(string id)
        {
            var authors = _bookmasterServerContext.Authors.AsQueryable().AsNoTracking();

            authors = authors.Where(author => author.Books.Any(book => book.Id == id));

            return authors;
        }
    }
}