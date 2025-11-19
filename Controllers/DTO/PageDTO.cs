using BookmasterServer.Models;


namespace BookmasterServer.Controllers.DTO
{
    [Serializable]
    public class PageDTO(int page, int totalPages, int pageSize, int totalBooks, List<Book> books)
    {
        public int page = page;
        public int totalPages = totalPages;
        public int pageSize = pageSize;
        public int totalBooks = totalBooks;
        public List<Book> books = books;
    }
}