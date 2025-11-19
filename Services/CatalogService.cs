using Azure;
using BookmasterServer.Controllers.DTO;
using BookmasterServer.Controllers.Request;
using BookmasterServer.Data;
using BookmasterServer.Models;
using BookmasterServer.Models.Interfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Drawing.Printing;

namespace BookmasterServer.Services
{
    public class CatalogService : IDisposable, ICatalogService
    {
        public readonly IBookRepository _bookRepository;

        public CatalogService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public void Dispose() { }

        public async Task<PageDTO> SearchBooks(SearchBookRequest searchBookRequest)
        {
            var bookFilter = new BookFilter(searchBookRequest.title, searchBookRequest.author,
                searchBookRequest.subject);

            var result =
                await _bookRepository.GetBooksByFilter(bookFilter, searchBookRequest.pageSize, searchBookRequest.page);

            var totalBooks = result.Count();
            var page = 1;
            var totalPages = 1;

            if (totalBooks > searchBookRequest.pageSize)
            {
                totalPages = totalBooks % searchBookRequest.pageSize > 0 ? totalBooks / searchBookRequest.pageSize + 1 : totalBooks / searchBookRequest.pageSize;

                page = searchBookRequest.page < totalPages ? searchBookRequest.page : totalPages;

                result = result.Skip(searchBookRequest.pageSize * (page - 1)).Take(searchBookRequest.pageSize);
            }

            return new PageDTO(page, totalPages, searchBookRequest.pageSize, totalBooks, result.OrderBy(book => book.Title).ToList());
        }

        public async Task<Book?> GetBookByKey(string bookKey)
        {
            var result =
                await _bookRepository.GetBookByKey(bookKey);

            return result;
        }

        public async Task<IQueryable<string>> GetCoversByBookKey(string bookKey)
        {
            var bookCovers =
                await _bookRepository.GetCoversByBookKey(bookKey);

            var result = bookCovers.Select(bookCover => bookCover.GetFilePath);

            return result;
        }
    }
}