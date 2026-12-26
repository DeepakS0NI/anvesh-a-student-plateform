using System.ComponentModel.DataAnnotations;

namespace Student.DTOs.Request
{
    public class VerifyOtpRequestDTO
    {
        [Required]
        [EmailAddress]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = string.Empty;
        [Required]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be 6 characters long.")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "OTP must be numeric.")]
        public string Otp { get; set; } = string.Empty;
    }

}
