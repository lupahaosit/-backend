using BookmasterServer.Model;
using BookmasterServer.Model.Interface;

namespace BookmasterServer.Repository
{
    public interface IBookRepository
    {
        public Task<IQueryable<Book>> GetBooksByFilter(BookFilter bookFilter, int page, int pageSize);

        public Task<Book?> GetBookById(string id);

        public Task<IQueryable<BookCover>> GetCoversByBookId(string id);

        public Task<IQueryable<Author>> GetAuthorsByBookId(string id);
    }
}