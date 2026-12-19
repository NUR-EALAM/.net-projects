using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tier_X_App.DAL.Model
{
    [Table("products")]
    public class Product
    {
        [Key]
        public Guid id { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        public string name { get; set; } = string.Empty;

        public string description { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 1000000, ErrorMessage = "Price must be greater than 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal price { get; set; }

        [Required]
        [Range(0, 100000, ErrorMessage = "Stock cannot be negative")]
        public int stock { get; set; }

        [Required]
        public Guid userId { get; set; }

        public User user { get; set; } = null!;

        public ICollection<Order> orders { get; set; } = new List<Order>();
    }
}