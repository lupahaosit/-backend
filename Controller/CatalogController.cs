using BookmasterServer.Config;
using BookmasterServer.DTO.Request;
using BookmasterServer.DTO.Response;
using BookmasterServer.Model;
using BookmasterServer.Service;
using Microsoft.AspNetCore.Mvc;

namespace BookmasterServer.Controller
{

    [Route("api/books")]
    [ApiController]
    public class CatalogController(ICatalogService catalogService) : ControllerBase
    {
        public readonly ICatalogService _catalogService = catalogService;

        // Поиск книг по критериям с пагинацией
        // GET /api/books?title=&author=&subject=&pageSize=&page=
        // Пример запроса: GET /api/books?title=boat&author=jerome&page=1
        [HttpGet]
        public async Task<ActionResult<BooksSearchResponse>> GetBooks(
            [FromQuery] string title = "",
            [FromQuery] string author = "",
            [FromQuery] string subject = "",
            [FromQuery] int pageSize = 50,
            [FromQuery] int page = 1)
        {
            try
            {
                SearchBooksRequest searchBooksRequest = new(title, author, subject, pageSize, page);

                var books = await _catalogService.SearchBooks(searchBooksRequest);

                return Ok(books); // Список книг и метаданные пагинации
            }
            catch (ValidationServiceException exception)
            {
                ModelState.AddModelError(exception.Parameter, exception.Message);
                ModelState.AddModelError("", "Некорректные метаданные страницы");
                return BadRequest(ModelState);
            }
        }

        // Получить полные данные о книге
        // GET /api/books/{id}
        // Пример запроса: GET api/books/2
        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBookById(
            [FromRoute] string id)
        {
            try
            {
                var book = await _catalogService.GetBookById(id);

                return Ok(book); // Полная информация о книге
            }
            catch (NotFoundServiceException exception)
            {
                return NotFound(new ErrorResponse(exception.Message));
            }
        }

        // Получить все обложки книги
        // GET api/books/{id}/covers
        // Пример запроса: GET api/books/2/covers
        [HttpGet("{id}/covers")]
        public async Task<ActionResult<List<string>>> GetCoversByBookId(
            [FromRoute] string id)
        {
            try
            {
                var book = await _catalogService.GetBookById(id);

                var bookCoversPaths = await _catalogService.GetCoversByBookId(id);

                //var bookCoversUrls = bookCoversPaths.Select(path => $"http://{Request.Host}{path}");

                var bookCoversUrls = bookCoversPaths;

                return Ok(bookCoversUrls); // Список URL обложек
            }
            catch (NotFoundServiceException exception)
            {
                return NotFound(new ErrorResponse(exception.Message));
            }
        }

        // Получить всех авторов книги
        // GET api/books/{id}/authors
        // Пример запроса: GET api/books/2/authors
        [HttpGet("{id}/authors")]
        public async Task<ActionResult<List<Author>>> GetAuthorsByBookId(
            [FromRoute] string id)
        {
            try
            {
                var book = await _catalogService.GetBookById(id);

                var authors = await _catalogService.GetAuthorsByBookId(id);

                return Ok(authors); // Список авторов
            }
            catch (NotFoundServiceException exception)
            {
                return NotFound(new ErrorResponse(exception.Message));
            }
        }
    }
}