using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTO.Books;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public BooksController(LibraryDbContext context)
        {
            _context = context;
        }

        // GET: api/books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookResponseDto>>> GetBooks()
        {
            var books = await _context.Books
                .AsNoTracking()
                .Select(book => new BookResponseDto
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    ISBN = book.ISBN,
                    PublishedYear = book.PublishedYear,
                    IsAvailable = book.IsAvailable,
                    CreatedAt = book.CreatedAt,
                    UpdatedAt = book.UpdatedAt
                })
                .ToListAsync();

            return Ok(books);
        }

        // GET: api/books/1
        [HttpGet("{id}")]
        public async Task<ActionResult<BookResponseDto>> GetBook(int id)
        {
            var book = await _context.Books
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(book => new BookResponseDto
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    ISBN = book.ISBN,
                    PublishedYear = book.PublishedYear,
                    IsAvailable = book.IsAvailable,
                    CreatedAt = book.CreatedAt,
                    UpdatedAt = book.UpdatedAt
                })
                .FirstOrDefaultAsync();

            if (book == null)
            {
                return NotFound(new
                {
                    message = $"Book with ID {id} was not found."
                });
            }

            return Ok(book);
        }

        //GET /api/Books/borrowed/count
        [HttpGet("borrowed/count")]
        public async Task<IActionResult> GetBorrowedBookCount()
        {
            var count = await _context.Books
                .CountAsync(x => x.IsAvailable == false);

            return Ok(count);
        }

        // POST: api/books
        [HttpPost]
        public async Task<ActionResult<BookResponseDto>> CreateBook(
            CreateBookDto request)
        {
            var isbnExists = await _context.Books
                .AnyAsync(x => x.ISBN == request.ISBN);

            if (isbnExists)
            {
                return Conflict(new
                {
                    message = "A book with this ISBN already exists."
                });
            }

            var now = DateTime.UtcNow;

            var book = new Book
            {
                Title = request.Title,
                Author = request.Author,
                ISBN = request.ISBN,
                PublishedYear = request.PublishedYear,
                IsAvailable = true,
                CreatedAt = now,
                UpdatedAt = now
            };

            _context.Books.Add(book);

            await _context.SaveChangesAsync();

            var response = new BookResponseDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublishedYear = book.PublishedYear,
                IsAvailable = book.IsAvailable,
                CreatedAt = book.CreatedAt,
                UpdatedAt = book.UpdatedAt
            };

            return CreatedAtAction(
                nameof(GetBook),
                new { id = book.Id },
                response);
        }

        // PUT: api/books/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(
            int id,
            UpdateBookDto request)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(x => x.Id == id);

            if (book == null)
            {
                return NotFound(new
                {
                    message = $"Book with ID {id} was not found."
                });
            }

            var isbnExists = await _context.Books
                .AnyAsync(x => x.ISBN == request.ISBN && x.Id != id);

            if (isbnExists)
            {
                return Conflict(new
                {
                    message = "Another book with this ISBN already exists."
                });
            }

            book.Title = request.Title;
            book.Author = request.Author;
            book.ISBN = request.ISBN;
            book.PublishedYear = request.PublishedYear;
            book.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/books/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(x => x.Id == id);

            if (book == null)
            {
                return NotFound(new
                {
                    message = $"Book with ID {id} was not found."
                });
            }

            var hasBorrowHistory = await _context.Borrowings
                .AnyAsync(x => x.BookId == id);

            if (hasBorrowHistory)
            {
                return Conflict(new
                {
                    message = "Cannot delete a book with borrowing history."
                });
            }

            _context.Books.Remove(book);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/books/search?keyword=clean
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<BookResponseDto>>> SearchBooks(
            [FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new
                {
                    message = "Keyword is required."
                });
            }

            var books = await _context.Books
                .AsNoTracking()
                .Where(x =>
                    x.Title.Contains(keyword) ||
                    x.Author.Contains(keyword))
                .Select(book => new BookResponseDto
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    ISBN = book.ISBN,
                    PublishedYear = book.PublishedYear,
                    IsAvailable = book.IsAvailable,
                    CreatedAt = book.CreatedAt,
                    UpdatedAt = book.UpdatedAt
                })
                .ToListAsync();

            return Ok(books);
        }
    }
}
