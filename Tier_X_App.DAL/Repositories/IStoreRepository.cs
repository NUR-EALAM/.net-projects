using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public enum OrderPlacementStatus
    {
        Placed,
        ProductNotFound,
        InsufficientStock
    }

    public sealed record OrderPlacementResult(OrderPlacementStatus Status, Order? Order);

    public interface IStoreRepository
    {
        Task<IEnumerable<Product>> GetProducts();
        Task<Product?> GetProductById(Guid id);
        Task CreateProduct(Product product);
        Task UpdateProduct(Product product);

        Task<IEnumerable<Order>> GetOrdersByUser(Guid userId);
        Task CreateOrder(Order order);
        Task<OrderPlacementResult> PlaceOrder(Guid userId, Guid productId, int quantity, string shippingAddress);
    }
}
