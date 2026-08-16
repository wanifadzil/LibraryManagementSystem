using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTO.BorrowRecords;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    
    [ApiController]
    [Route("api/borrow-records")]
    public class BorrowRecordsController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public BorrowRecordsController(LibraryDbContext context)
        {
            _context = context;
        }

        // GET: api/borrow-records
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BorrowRecordResponseDto>>> GetBorrowRecords()
        {
            var records = await _context.Borrowings
                .AsNoTracking()
                .Select(x => new BorrowRecordResponseDto
                {
                    Id = x.Id,
                    BookId = x.BookId,
                    BookTitle = x.Book.Title,
                    MemberId = x.MemberId,
                    MemberName = x.Member.Name,
                    BorrowedAt = x.BorrowedAt,
                    ReturnedAt = x.ReturnedAt
                })
                .ToListAsync();

            return Ok(records);
        }

        // GET: api/borrow-records/1
        [HttpGet("{id}")]
        public async Task<ActionResult<BorrowRecordResponseDto>> GetBorrowRecord(
            int id)
        {
            var record = await _context.Borrowings
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new BorrowRecordResponseDto
                {
                    Id = x.Id,
                    BookId = x.BookId,
                    BookTitle = x.Book.Title,
                    MemberId = x.MemberId,
                    MemberName = x.Member.Name,
                    BorrowedAt = x.BorrowedAt,
                    ReturnedAt = x.ReturnedAt
                })
                .FirstOrDefaultAsync();

            if (record == null)
            {
                return NotFound(new
                {
                    message = $"Borrow record with ID {id} was not found."
                });
            }

            return Ok(record);
        }

        //GET /api/borrow-records/book/5
        [HttpGet("book/{bookId}")]
        public async Task<ActionResult<IEnumerable<BorrowRecordResponseDto>>> GetByBookId(int bookId)
        {
            var borrowings = await _context.Borrowings
                .AsNoTracking()
                .Where(x => x.BookId == bookId)
                .Select(x => new BorrowRecordResponseDto
                {
                    Id = x.Id,
                    BookId = x.BookId,
                    BookTitle = x.Book.Title,
                    MemberId = x.MemberId,
                    MemberName = x.Member.Name,
                    BorrowedAt = x.BorrowedAt,
                    ReturnedAt = x.ReturnedAt
                })
                .ToListAsync();

            if (!borrowings.Any())
            {
                return NotFound(new
                {
                    message = $"No borrow records found for Book ID {bookId}."
                });
            }

            return Ok(borrowings);
        }

        //GET /api/borrow-records/member/2
        [HttpGet("member/{memberId}")]
        public async Task<ActionResult<IEnumerable<BorrowRecordResponseDto>>> GetByMemberId(int memberId)
        {
            var borrowings = await _context.Borrowings
                .AsNoTracking()
                .Where(x => x.MemberId == memberId)
                .Select(x => new BorrowRecordResponseDto
                {
                    Id = x.Id,
                    BookId = x.BookId,
                    BookTitle = x.Book.Title,
                    MemberId = x.MemberId,
                    MemberName = x.Member.Name,
                    BorrowedAt = x.BorrowedAt,
                    ReturnedAt = x.ReturnedAt
                })
                .ToListAsync();

            if (!borrowings.Any())
            {
                return NotFound(new
                {
                    message = $"No borrow records found for Member ID {memberId}."
                });
            }

            return Ok(borrowings);
        }

        // POST: api/borrow-records
        [HttpPost]
        public async Task<ActionResult<BorrowRecordResponseDto>> BorrowBook(
            CreateBorrowRecordDTO request)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(x => x.Id == request.BookId);

            if (book == null)
            {
                return NotFound(new
                {
                    message = $"Book with ID {request.BookId} was not found."
                });
            }

            var member = await _context.Members
                .FirstOrDefaultAsync(x => x.Id == request.MemberId);

            if (member == null)
            {
                return NotFound(new
                {
                    message = $"Member with ID {request.MemberId} was not found."
                });
            }

            if (!book.IsAvailable)
            {
                return Conflict(new
                {
                    message = "Book is currently borrowed."
                });
            }

            var now = DateTime.UtcNow;

            var record = new BorrowRecord
            {
                BookId = book.Id,
                MemberId = member.Id,
                BorrowedAt = now
            };

            book.IsAvailable = false;
            book.UpdatedAt = now;

            _context.Borrowings.Add(record);

            await _context.SaveChangesAsync();

            var response = new BorrowRecordResponseDto
            {
                Id = record.Id,
                BookId = book.Id,
                BookTitle = book.Title,
                MemberId = member.Id,
                MemberName = member.Name,
                BorrowedAt = record.BorrowedAt,
                ReturnedAt = record.ReturnedAt
            };

            return CreatedAtAction(
                nameof(GetBorrowRecord),
                new { id = record.Id },
                response);
        }

        // PUT: api/borrow-records/1/return
        [HttpPut("{id}/return")]
        public async Task<IActionResult> ReturnBook(int id)
        {
            var record = await _context.Borrowings
                .Include(x => x.Book)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (record == null)
            {
                return NotFound(new
                {
                    message = $"Borrow record with ID {id} was not found."
                });
            }

            if (record.ReturnedAt.HasValue)
            {
                return Conflict(new
                {
                    message = "This book has already been returned."
                });
            }

            var now = DateTime.UtcNow;

            record.ReturnedAt = now;

            record.Book.IsAvailable = true;
            record.Book.UpdatedAt = now;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        //PUT /api/borrow-records/member/2/return
        [HttpPut("member/{memberId}/return")]
        public async Task<IActionResult> ReturnBooksByMemberId(int memberId)
        {
            var memberExists = await _context.Members
            .AnyAsync(x => x.Id == memberId);

            if (!memberExists)
            {
                return NotFound(new
                {
                    message = $"Member with ID {memberId} was not found."
                });
            }

            var borrowRecords = await _context.Borrowings
                .Include(x => x.Book)
                .Where(x => x.MemberId == memberId && x.ReturnedAt == null)
                .ToListAsync();

            if (!borrowRecords.Any())
            {
                return NotFound("No borrowed books found for this member.");
            }

            var now = DateTime.UtcNow;

            foreach (var record in borrowRecords)
            {
                record.ReturnedAt = now;
                record.Book.IsAvailable = true;
                record.Book.UpdatedAt = now;
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
