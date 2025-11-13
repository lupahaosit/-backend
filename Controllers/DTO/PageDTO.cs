using BookmasterServer.Models;

namespace BookmasterServer.Controllers.DTO
{
    [Serializable]
    public class PageDTO
    {
        public List<Book> books;
        public int page;
        public int pageSize;
        public int countBooks;

        public PageDTO(List<Book> books, int page, int pageSize, int countBooks)
        {
            this.books = books;
            this.page = page;
            this.pageSize = pageSize;
            this.countBooks = countBooks;
        }
    }
}