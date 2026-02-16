using System.ComponentModel.DataAnnotations;

namespace UserManagementApi.Models
{
    /// <summary>
    /// Data transfer object for creating and updating users.
    /// Separates the API contract from the internal model.
    /// </summary>
    public class UserDto
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required.")]
        [RegularExpression("^(Admin|User|Manager)$", ErrorMessage = "Role must be Admin, User, or Manager.")]
        public string Role { get; set; } = "User";
    }
}
