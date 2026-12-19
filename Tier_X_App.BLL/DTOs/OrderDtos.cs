using System.ComponentModel.DataAnnotations;

namespace Tier_X_App.BLL.DTOs
{
    public class OrderCreateDto
    {
        [Required]
        public Guid productId { get; set; }

        [Required]
        [Range(1, 10000, ErrorMessage = "Quantity must be at least 1")]
        public int quantity { get; set; }

        [Required(ErrorMessage = "Shipping address is required")]
        public string shippingAddress { get; set; } = string.Empty;
    }

    public class OrderReadDto
    {
        public Guid id { get; set; }
        public DateTime orderDate { get; set; }
        public string productName { get; set; } = string.Empty;
        public int quantity { get; set; }
        public decimal totalPrice { get; set; }
        public string shippingAddress { get; set; } = string.Empty;
    }
}