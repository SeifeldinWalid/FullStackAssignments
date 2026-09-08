using System.ComponentModel.DataAnnotations;

namespace DotNet_Template_31.DTOs
{
    public class UserLoginRequestDto
    {
        [Required]
        [EmailAddress]
        [MaxLength(50)]
        public string Email { get; set; }

        [Required]
        [MaxLength(50)]
        public string Password { get; set; }
    }
}
