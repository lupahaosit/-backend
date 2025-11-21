using BookmasterServer.Controller.Request;
using BookmasterServer.Controller.Response;

namespace BookmasterServer.Service
{
    public interface ICatalogService
    {
        public Task<BooksSearchResponse> SearchBooks(SearchBooksRequest searchBooksRequest);

        public Task<BookDetailsResponse?> GetBookById(string id);

        public Task<List<string>> GetCoversByBookId(string id);

        public Task<List<AuthorDetailsResponse>> GetAuthorsByBookId(string id);
    }
}