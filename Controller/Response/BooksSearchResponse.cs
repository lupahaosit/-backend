using BookmasterServer.Model;
using Newtonsoft.Json;


namespace BookmasterServer.Controller.Response
{
    [Serializable]
    public sealed class BooksSearchResponse(int page, int totalPages, int pageSize, int totalBooks, List<Book> books)
    {
        public readonly int page = page;
        public readonly int totalPages = totalPages;
        public readonly int pageSize = pageSize;
        public readonly int totalBooks = totalBooks;
        [JsonProperty("books")]
        public readonly List<BookCropped> booksCropped = books.Select(book => new BookCropped(book.Id, book.Title, book.Authors)).ToList();

        public sealed class BookCropped(string id, string title, List<Author> authors)
        {
            public readonly string id = id;
            public readonly string title = title;
            [JsonProperty("authors")]
            public readonly List<AuthorCropped> authorsCropped = authors.Select(author => new AuthorCropped(author.Id, author.Name)).ToList();

            public sealed class AuthorCropped(string id, string name)
            {
                public readonly string id = id;
                public readonly string name = name;
            }
        }
    }
}