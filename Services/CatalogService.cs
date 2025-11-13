using BookmasterServer.Controllers.Request;
using BookmasterServer.Models.Interfaces;
using BookmasterServer.Controllers.DTO;

namespace BookmasterServer.Services
{
    public class CatalogService : IDisposable, ICatalogService
    {
        public readonly IBookRepository _bookRepository;

        public CatalogService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }
        
        public void Dispose()
        {
            
        }

        public async Task<PageDTO> SearchBooks(SearchBookRequest searchBookRequest)
        {
            var bookFilter = new BookFilter(searchBookRequest.title, searchBookRequest.authors,
                searchBookRequest.subjects);
            
            var result =
                await _bookRepository.GetBookByFilter(bookFilter, searchBookRequest.page, searchBookRequest.pageSize);
            
            var countBooks = await _bookRepository.GetCountBooks();
            
            return new PageDTO(result, searchBookRequest.page, searchBookRequest.pageSize, countBooks);
        }
    }
}