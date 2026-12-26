
using System.ComponentModel.DataAnnotations;

namespace Student.DTOs.Request
{
    public class StudentUpdateRequestDTO
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string Mobile { get; set; } = string.Empty;
    }
}
