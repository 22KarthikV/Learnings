using Microsoft.AspNetCore.Mvc;
using AsyncWebAPI.Models;
using AsyncWebAPI.Repositories;

namespace AsyncWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        


        private readonly IBookRepository _bookRepository;

        public BooksController(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
        {
            var books = await _bookRepository.GetAllBooksAsync();
            return Ok(books);
        }


        [HttpGet("{id:int}")]
        public async Task<ActionResult<Book>> GetBook(int id)
        {
            var book = await _bookRepository.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);

        }

        [HttpPost]
        public async Task<ActionResult<Book>> PostBook([FromBody]Book book)
        {
            var createdBook = await _bookRepository.AddBooksAsync(book);

            return CreatedAtAction(nameof(GetBook), new { id = createdBook.BookId }, createdBook);


        }

    }
}
