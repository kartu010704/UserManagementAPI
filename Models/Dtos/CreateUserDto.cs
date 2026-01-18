
using System.ComponentModel.DataAnnotations;

namespace UserManagementApi.Models.Dtos
{
    public class CreateUserDto
    {
        [Required]
        [MinLength(2)]
        [MaxLength(80)]
        public string? Name { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [RegularExpression("^(user|admin)$", ErrorMessage = "Role must be 'user' or 'admin'.")]
        public string? Role { get; set; } = "user";
    }
}

