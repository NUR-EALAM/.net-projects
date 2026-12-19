using System.ComponentModel.DataAnnotations.Schema;

namespace Tier_X_App.DAL.Model;

[Table("cart_items")]
public class CartItem
{
    public Guid customerId { get; set; }
    public Guid productId { get; set; }
    public int quantity { get; set; }
    public Customer customer { get; set; } = null!;
    public Product product { get; set; } = null!;
}
