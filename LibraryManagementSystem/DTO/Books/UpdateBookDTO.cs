using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.DTO.Books
{
    public class UpdateBookDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Author { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string ISBN { get; set; } = string.Empty;

        public int PublishedYear { get; set; }
    }
}
