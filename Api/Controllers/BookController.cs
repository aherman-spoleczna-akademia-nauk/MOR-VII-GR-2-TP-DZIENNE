using Api.Dtos;
using Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BookController(IBookService bookService) : ControllerBase
    {
        // GET api/books?title=...&author=...
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<BookDto>>> GetBooks(
            [FromQuery] string? title,
            [FromQuery] string? author,
            CancellationToken cancellationToken)
        {
            var books = await bookService.GetBooksAsync(title, author, cancellationToken);
            return Ok(books);
        }

        // GET api/books/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BookDto>> GetBook(Guid id, CancellationToken cancellationToken)
        {
            var book = await bookService.GetBookByIdAsync(id, cancellationToken);
            return book is null ? NotFound() : Ok(book);
        }

        // POST api/books
        [HttpPost]
        public async Task<ActionResult<BookDto>> AddBook([FromBody] CreateBookDto dto, CancellationToken cancellationToken)
        {
            var book = await bookService.AddBookAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetBook), new { id = book.BookId }, book);
        }

        // DELETE api/books/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteBook(Guid id, CancellationToken cancellationToken)
        {
            var deleted = await bookService.DeleteBookAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
    }
}
