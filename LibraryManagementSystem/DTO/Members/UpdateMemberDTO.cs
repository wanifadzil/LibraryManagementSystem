using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.DTO.Members
{
    public class UpdateMemberDTO
    {
        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;
    }
}
