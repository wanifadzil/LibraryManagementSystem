namespace LibraryManagementSystem.DTO.BorrowRecords
{
    public class BorrowRecordResponseDto
    {
        public int Id { get; set; }

        public int BookId { get; set; }

        public string BookTitle { get; set; } = string.Empty;

        public int MemberId { get; set; }

        public string MemberName { get; set; } = string.Empty;

        public DateTime BorrowedAt { get; set; }

        public DateTime? ReturnedAt { get; set; }

    }
}
