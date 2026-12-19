using System.ComponentModel.DataAnnotations;

namespace Tier_X_App.BLL.DTOs
{
    public class ProductCreateDto
    {
        [Required(ErrorMessage = "Product name is required")]
        public string name { get; set; } = string.Empty;

        public string description { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 1000000, ErrorMessage = "Price must be greater than 0")]
        public decimal price { get; set; }

        [Required]
        [Range(0, 100000, ErrorMessage = "Stock cannot be negative")]
        public int stock { get; set; }
    }

    public class ProductReadDto
    {
        public Guid id { get; set; }
        public string name { get; set; } = string.Empty;
        public string description { get; set; } = string.Empty;
        public decimal price { get; set; }
        public int stock { get; set; }
        public string sellerEmail { get; set; } = string.Empty;
    }
}