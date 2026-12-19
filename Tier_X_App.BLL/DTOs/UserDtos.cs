using System.ComponentModel.DataAnnotations;

namespace Tier_X_App.BLL.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(12, ErrorMessage = "Password must be at least 12 characters long")]
        public string password { get; set; } = string.Empty;

        [MaxLength(256)]
        public string? adminBootstrapKey { get; set; }
    }

    public class LoginDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        public string password { get; set; } = string.Empty;
    }

    public class UserReadDto
    {
        public Guid id { get; set; }
        public string email { get; set; } = string.Empty;
        public string role { get; set; } = string.Empty;
    }
    public class CreateEmployeeDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Password is required")]
        [MinLength(12, ErrorMessage = "Password must be at least 12 characters long")]
        public string password { get; set; } = string.Empty;
        public string role { get; set; } = "Employee";
    }
    public class UpdateEmployeeDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Current password is required")]
        public string password { get; set; } = string.Empty;
        [MinLength(12, ErrorMessage = "New password must be at least 12 characters long")]
        public string? newPassword { get; set; }
    }
}
