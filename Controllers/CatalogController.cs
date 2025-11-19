using BookmasterServer.Controllers.DTO;
using BookmasterServer.Controllers.Request;
using BookmasterServer.Models;
using BookmasterServer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using System;

namespace BookmasterServer.Controllers
{

    [Route("api/books")]
    [ApiController]
    public class CatalogController : ControllerBase
    {
        public ICatalogService _catalogService;

        public CatalogController(ICatalogService catalogService)
        {
            _catalogService = catalogService;
        }

        // Поиск книг по критериям с пагинацией
        // GET api/books
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<PageDTO>> GetBooks(
            [FromQuery] string title = "",
            [FromQuery] string author = "",
            [FromQuery] string subject = "",
            [FromQuery] int pageSize = 50,
            [FromQuery] int page = 1)
        {
            if (pageSize < 1 || pageSize > 100)
                ModelState.AddModelError("pageSize", "Размер страницы должен находиться в диапазоне от 1 до 100");

            if (page < 1)
                ModelState.AddModelError("page", "Страница не может быть отрицательной");

            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Некорректные данные");
                return BadRequest(ModelState);
            }

            SearchBookRequest searchBookRequest = new(title, author, subject, pageSize, page);

            var result = await _catalogService.SearchBooks(searchBookRequest);

            return result; // Список книг и метаданные пагинации
        }

        // Получить полные данные о книге
        // GET api/books/2
        [HttpGet("{bookKey}")]
        public async Task<ActionResult<Book>> GetBookByKey(
            [FromRoute] string bookKey)
        {
            var result = await _catalogService.GetBookByKey(bookKey);

            if (result == null)
                return NotFound("Книга не найдена");

            return result; // Полная информация о книге
        }

        // Получить все обложки книги
        // GET api/books/2/covers
        [HttpGet("{bookKey}/covers")]
        public async Task<ActionResult<List<string>>> GetCoversByBookKey(
            [FromRoute] string bookKey)
        {
            var book = await _catalogService.GetBookByKey(bookKey);

            if (book == null)
                return NotFound("Книга не найдена");

            var bookCoversPaths = await _catalogService.GetCoversByBookKey(bookKey);

            var result = bookCoversPaths.Select(path => Request.Host + path).ToList();

            return result; // Список URL обложек
        }

        // Получить всех авторов книги
        // GET api/books/2/authors
        [HttpGet("{bookKey}/authors")]
        public async Task<ActionResult<List<Author>>> GetAuthorsByBookKey(
            [FromRoute] string bookKey)
        {
            var book = await _catalogService.GetBookByKey(bookKey);

            if (book == null)
                return NotFound("Книга не найдена");

            var result = book.Authors;

            return result; // Список авторов
        }
    }
}