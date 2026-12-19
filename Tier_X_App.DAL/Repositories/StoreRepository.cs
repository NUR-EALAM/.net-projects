using Microsoft.EntityFrameworkCore;
using Tier_X_App.DAL.EF;
using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public class StoreRepository : IStoreRepository
    {
        private readonly AppDbContext _context;

        public StoreRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetProducts()
        {
            return await _context.Products.Include(p => p.user).ToListAsync();
        }

        public async Task<Product?> GetProductById(Guid id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task CreateProduct(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateProduct(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Order>> GetOrdersByUser(Guid userId)
        {
            return await _context.Orders
                .Include(o => o.product)
                .Where(o => o.userId == userId)
                .ToListAsync();
        }

        public async Task CreateOrder(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
        }

        public async Task<OrderPlacementResult> PlaceOrder(Guid userId, Guid productId, int quantity, string shippingAddress)
        {
            if (quantity < 1) throw new ArgumentOutOfRangeException(nameof(quantity));

            await using var transaction = await _context.Database.BeginTransactionAsync();
            var updated = await _context.Products
                .Where(product => product.id == productId && product.stock >= quantity)
                .ExecuteUpdateAsync(update => update.SetProperty(
                    product => product.stock,
                    product => product.stock - quantity));

            if (updated == 0)
            {
                var productExists = await _context.Products.AnyAsync(product => product.id == productId);
                await transaction.RollbackAsync();
                return new(
                    productExists ? OrderPlacementStatus.InsufficientStock : OrderPlacementStatus.ProductNotFound,
                    null);
            }

            // ExecuteUpdate bypasses the change tracker, so load the current
            // product after reserving stock and create the order in this transaction.
            var reservedProduct = await _context.Products.SingleAsync(product => product.id == productId);
            var order = new Order
            {
                id = Guid.NewGuid(),
                orderDate = DateTime.UtcNow,
                userId = userId,
                productId = productId,
                product = reservedProduct,
                quantity = quantity,
                shippingAddress = shippingAddress,
                totalPrice = reservedProduct.price * quantity
            };

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return new(OrderPlacementStatus.Placed, order);
        }
    }
}
