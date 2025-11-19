using BookmasterServer.Controllers.DTO;
using BookmasterServer.Controllers.Request;
using BookmasterServer.Models;

namespace BookmasterServer.Services
{
    public interface ICatalogService
    {
        public Task<PageDTO> SearchBooks(SearchBookRequest searchBookRequest);

        public Task<Book?> GetBookByKey(string bookKey);

        public Task<IQueryable<string>> GetCoversByBookKey(string bookKey); 
    }
}