
using System.ComponentModel.DataAnnotations;

namespace UserManagementApi.Models.Dtos;

public class UpdateUserDto
{
    [MinLength(2)]
    [MaxLength(80)]
    public string? Name { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    [RegularExpression("^(user|admin)$", ErrorMessage = "Role must be 'user' or 'admin'.")]
    public string? Role { get; set; }

    // Custom validation: at least one field must be provided.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Name is null && Email is null && Role is null)
            yield return new ValidationResult("At least one field (name, email, or role) must be provided.",
                new[] { nameof(Name), nameof(Email), nameof(Role) });
    }
}
