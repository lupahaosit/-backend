namespace BookmasterServer.Models.Interfaces
{
    public interface IBookRepository
    {
        public Task<IQueryable<Book>> GetBooksByFilter(BookFilter bookFilter, int page, int pageSize);

        public Task<Book?> GetBookByKey(string bookKey);

        public Task<IQueryable<BookCover>> GetCoversByBookKey(string bookKey);
    }
}