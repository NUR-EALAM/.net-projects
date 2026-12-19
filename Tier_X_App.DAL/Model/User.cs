using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tier_X_App.DAL.Model
{
    [Table("users")]
    public class User
    {
        [Key]
        public Guid id { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long")]
        public string password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required")]
        public string role { get; set; } = "Customer"; // "Admin" or "Customer"

        // 2 Models per User
        public ICollection<Product> products { get; set; } = new List<Product>();
        public ICollection<Order> orders { get; set; } = new List<Order>();
    }
}