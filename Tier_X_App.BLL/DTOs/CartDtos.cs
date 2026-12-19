using System.ComponentModel.DataAnnotations;

namespace Tier_X_App.BLL.DTOs;

public class CartQuantityDto
{
    [Range(1, 100000)]
    public int quantity { get; set; }
}

public class CartItemDto
{
    public Guid productId { get; set; }
    public string productName { get; set; } = string.Empty;
    public decimal price { get; set; }
    public int quantity { get; set; }
    public decimal subtotal { get; set; }
}
