using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tier_X_App.DAL.Model
{
    [Table("orders")]
    public class Order
    {
        [Key]
        public Guid id { get; set; }

        public DateTime orderDate { get; set; } = DateTime.UtcNow;

        [Required]
        [Range(1, 10000, ErrorMessage = "Quantity must be at least 1")]
        public int quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal totalPrice { get; set; }

        [Required(ErrorMessage = "Shipping address is required")]
        public string shippingAddress { get; set; } = string.Empty;

        [Required]
        public Guid productId { get; set; }

        public Product product { get; set; } = null!;

        [Required]
        public Guid userId { get; set; }

        public User user { get; set; } = null!;
    }
}