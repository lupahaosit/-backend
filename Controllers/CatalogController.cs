using BookmasterServer.Controllers.Request;
using BookmasterServer.Controllers.DTO;
using BookmasterServer.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookmasterServer.Controllers
{
    
    [Route("api/")]
    [ApiController]
    public class CatalogController : ControllerBase
    {
        public  ICatalogService _catalogService;

        public CatalogController(ICatalogService catalogService)
        {
            _catalogService = catalogService;
        }
        
        [HttpGet("books")]
        public async Task<ActionResult<PageDTO>> GetCustomer(SearchBookRequest searchBookRequest)
        {
            var result = await _catalogService.SearchBooks(searchBookRequest);

            return result;
        }
    }
}