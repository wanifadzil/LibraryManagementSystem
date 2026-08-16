using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class BorrowRecord
    {
        public int Id { get; set; }

        [Required]
        public int BookId { get; set; }

        [Required]
        public int MemberId { get; set; }

        public DateTime BorrowedAt { get; set; }

        public DateTime? ReturnedAt { get; set; }

        public Book Book { get; set; } = null!;

        public Member Member { get; set; } = null!;
    }
}
