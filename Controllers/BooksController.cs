using LibraryManagement.API.DTOs;
using LibraryManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        // GET: api/books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAll()
        {
            var books = await _bookService.GetAllAsync();
            return Ok(books);
        }

        // GET: api/books/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<BookDto>> GetById(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book is null)
            {
                return NotFound($"Id {id} olan kitap bulunamadi.");
            }

            return Ok(book);
        }

        // GET: api/books/category/2
        [HttpGet("category/{categoryId:int}")]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetByCategoryId(int categoryId)
        {
            var books = await _bookService.GetByCategoryIdAsync(categoryId);
            return Ok(books);
        }

        // POST: api/books
        [HttpPost]
        public async Task<ActionResult<BookDto>> Create([FromBody] CreateBookDto dto)
        {
            var created = await _bookService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/books/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBookDto dto)
        {
            var updated = await _bookService.UpdateAsync(id, dto);
            if (!updated)
            {
                return NotFound($"Id {id} olan kitap bulunamadi.");
            }

            return NoContent();
        }

        // DELETE: api/books/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _bookService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound($"Id {id} olan kitap bulunamadi.");
            }

            return NoContent();
        }
    }
}
