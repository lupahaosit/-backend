using BookmasterServer.Config;
using BookmasterServer.DTO.Filter;
using BookmasterServer.DTO.Request;
using BookmasterServer.DTO.Response;
using BookmasterServer.Repository;
using Microsoft.EntityFrameworkCore;

namespace BookmasterServer.Service
{
    public class CatalogService(IBookRepository bookRepository) : IDisposable, ICatalogService
    {
        public readonly IBookRepository _bookRepository = bookRepository;

        public void Dispose() { }

        public async Task<BooksSearchResponse> SearchBooks(SearchBooksRequest searchBooksRequest)
        {
            ValidateSearchBooksRequest(searchBooksRequest);

            var bookFilter = new BookFilter(searchBooksRequest.title, searchBooksRequest.author, searchBooksRequest.subject);

            var books = await _bookRepository.GetBooksByFilter(bookFilter, searchBooksRequest.pageSize, searchBooksRequest.page);

            var totalBooks = await books.CountAsync();
            var page = 1;
            var totalPages = 1;

            if (totalBooks > searchBooksRequest.pageSize)
            {
                totalPages = totalBooks % searchBooksRequest.pageSize > 0 ? totalBooks / searchBooksRequest.pageSize + 1 : totalBooks / searchBooksRequest.pageSize;

                page = searchBooksRequest.page < totalPages ? searchBooksRequest.page : totalPages;

                books = books.Skip(searchBooksRequest.pageSize * (page - 1)).Take(searchBooksRequest.pageSize);
            }

            var booksSearchResponse = new BooksSearchResponse(page, totalPages, searchBooksRequest.pageSize, totalBooks, await books.ToListAsync());

            return booksSearchResponse;
        }

        public async Task<BookDetailsResponse?> GetBookById(string id)
        {
            var book = await _bookRepository.GetBookById(id);

            return book != null ? new BookDetailsResponse(book) : throw new NotFoundServiceException($"Книга с идентификатором {id} не найдена");
        }

        public async Task<List<string>> GetCoversByBookId(string id)
        {
            var bookCovers = await _bookRepository.GetCoversByBookId(id);

            //var bookCoversPaths = bookCovers.Select(bookCover => bookCover.GetFilePath);

            var bookCoversPaths = bookCovers.Select(r => r.FileName);

            return await bookCoversPaths.ToListAsync();
        }

        public async Task<List<AuthorDetailsResponse>> GetAuthorsByBookId(string id)
        {
            var authors = await _bookRepository.GetAuthorsByBookId(id);

            var authorsDetailsResponse = await authors.Select(author => new AuthorDetailsResponse(author)).ToListAsync();

            return authorsDetailsResponse;
        }

        private static void ValidateSearchBooksRequest(SearchBooksRequest searchBooksRequest)
        {
            if (searchBooksRequest.pageSize < 1 || searchBooksRequest.pageSize > 100)
                throw new ValidationServiceException("Размер страницы должен находиться в диапазоне от 1 до 100", "pageSize");

            if (searchBooksRequest.page < 1)
                throw new ValidationServiceException("Страница не может быть отрицательной", "page");
        }
    }
}