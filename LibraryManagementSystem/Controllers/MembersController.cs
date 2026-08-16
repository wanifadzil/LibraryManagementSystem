using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTO.Members;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    
    [ApiController]
    [Route("api/members")]
    public class MembersController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public MembersController(LibraryDbContext context)
        {
            _context = context;
        }

        // GET: api/members
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MemberResponseDto>>> GetMembers()
        {
            var members = await _context.Members
                .AsNoTracking()
                .Select(member => new MemberResponseDto
                {
                    Id = member.Id,
                    Name = member.Name,
                    Email = member.Email,
                    CreatedAt = member.CreatedAt,
                    UpdatedAt = member.UpdatedAt
                })
                .ToListAsync();

            return Ok(members);
        }

        // GET: api/members/1
        [HttpGet("{id}")]
        public async Task<ActionResult<MemberResponseDto>> GetMember(int id)
        {
            var member = await _context.Members
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(member => new MemberResponseDto
                {
                    Id = member.Id,
                    Name = member.Name,
                    Email = member.Email,
                    CreatedAt = member.CreatedAt,
                    UpdatedAt = member.UpdatedAt
                })
                .FirstOrDefaultAsync();

            if (member == null)
            {
                return NotFound(new
                {
                    message = $"Member with ID {id} was not found."
                });
            }

            return Ok(member);
        }

        // POST: api/members
        [HttpPost]
        public async Task<ActionResult<MemberResponseDto>> CreateMember(
            CreateMemberDTO request)
        {
            var emailExists = await _context.Members
                .AnyAsync(x => x.Email == request.Email);

            if (emailExists)
            {
                return Conflict(new
                {
                    message = "A member with this email already exists."
                });
            }

            var now = DateTime.UtcNow;

            var member = new Member
            {
                Name = request.Name,
                Email = request.Email,
                CreatedAt = now,
                UpdatedAt = now
            };

            _context.Members.Add(member);

            await _context.SaveChangesAsync();

            var response = new MemberResponseDto
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                CreatedAt = member.CreatedAt,
                UpdatedAt = member.UpdatedAt
            };

            return CreatedAtAction(
                nameof(GetMember),
                new { id = member.Id },
                response);
        }

        // PUT: api/members/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMember(
            int id,
            UpdateMemberDTO request)
        {
            var member = await _context.Members
                .FirstOrDefaultAsync(x => x.Id == id);

            if (member == null)
            {
                return NotFound(new
                {
                    message = $"Member with ID {id} was not found."
                });
            }

            var emailExists = await _context.Members
                .AnyAsync(x =>
                    x.Email == request.Email &&
                    x.Id != id);

            if (emailExists)
            {
                return Conflict(new
                {
                    message = "Another member with this email already exists."
                });
            }

            member.Name = request.Name;
            member.Email = request.Email;
            member.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/members/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMember(int id)
        {
            var member = await _context.Members
                .FirstOrDefaultAsync(x => x.Id == id);

            if (member == null)
            {
                return NotFound(new
                {
                    message = $"Member with ID {id} was not found."
                });
            }

            var hasBorrowHistory = await _context.Borrowings
                .AnyAsync(x => x.MemberId == id);

            if (hasBorrowHistory)
            {
                return Conflict(new
                {
                    message = "Cannot delete a member with borrowing history."
                });
            }

            _context.Members.Remove(member);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
