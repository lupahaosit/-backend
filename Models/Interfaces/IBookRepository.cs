namespace BookmasterServer.Models.Interfaces
{
    public interface IBookRepository
    {
        public Task<List<Book>> GetBookByFilter(BookFilter bookFilter, int page, int pageSize);

        public Task<int> GetCountBooks();
    }
}