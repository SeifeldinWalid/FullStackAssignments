using DotNet_Template_31.Enums;
using System.ComponentModel.DataAnnotations;

namespace DotNet_Template_31.DTOs
{
    public class CreateUserRequestDto
    {
        public int Id { get; set; } = 0;

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(50)]
        public string Email { get; set; }

        [Required]
        [MaxLength(50)]
        public string Password { get; set; }

        public Role Role { get; set; } = Role.User;
        public Departments Department { get; set; } = Departments.HR;


    }
}
