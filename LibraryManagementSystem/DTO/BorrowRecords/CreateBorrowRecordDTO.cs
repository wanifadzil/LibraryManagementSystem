using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.DTO.BorrowRecords
{
    public class CreateBorrowRecordDTO
    {
        [Required]
        public int BookId { get; set; }

        [Required]
        public int MemberId { get; set; }
    }
}
