//using Microsoft.EntityFrameworkCore;
//using Microsoft.AspNetCore.Mvc;
//using BookmasterServer.Models;
//using BookmasterServer.Data;

//namespace BookmasterServer.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class BooksController : ControllerBase
//    {
//        private readonly BookmasterServerContext _context;

//        public BooksController(BookmasterServerContext context)
//        {
//            _context = context;
//        }

//        // GET: api/Books
//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<Book>>> OldGetBooks()
//        {
//            return await _context.Books.ToListAsync();
//        }

//        // GET: api/Books/5
//        [HttpGet("{id}")]
//        public async Task<ActionResult<Book>> OldGetBook([FromRoute] string id)
//        {
//            var book = await _context.Books.FindAsync(id);

//            if (book == null)
//            {
//                return NotFound();
//            }

//            return book;
//        }

//        // PUT: api/Books/5
//        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
//        [HttpPut("{id}")]
//        public async Task<IActionResult> OldPutBook(string id, Book book)
//        {
//            if (id != book.Key)
//            {
//                return BadRequest();
//            }

//            _context.Entry(book).State = EntityState.Modified;

//            try
//            {
//                await _context.SaveChangesAsync();
//            }
//            catch (DbUpdateConcurrencyException)
//            {
//                if (!OldBookExists(id))
//                {
//                    return NotFound();
//                }
//                else
//                {
//                    throw;
//                }
//            }

//            return NoContent();
//        }

//        // POST: api/Books
//        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
//        [HttpPost]
//        public async Task<ActionResult<Book>> OldPostBook(Book book)
//        {
//            _context.Books.Add(book);

//            try
//            {
//                await _context.SaveChangesAsync();
//            }
//            catch (DbUpdateException)
//            {
//                if (OldBookExists(book.Key))
//                {
//                    return Conflict();
//                }
//                else
//                {
//                    throw;
//                }
//            }

//            return CreatedAtAction("GetBook", new { id = book.Key }, book);
//        }

//        // DELETE: api/Books/5
//        [HttpDelete("{id}")]
//        public async Task<IActionResult> OldDeleteBook(string id)
//        {
//            var book = await _context.Books.FindAsync(id);
//            if (book == null)
//            {
//                return NotFound();
//            }

//            _context.Books.Remove(book);
//            await _context.SaveChangesAsync();

//            return NoContent();
//        }

//        private bool OldBookExists(string id)
//        {
//            return _context.Books.Any(e => e.Key == id);
//        }
//    }
//}
