using Microsoft.EntityFrameworkCore;
using Tier_X_App.DAL.EF;
using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories;

public interface ICartRepository
{
    Task<bool> CustomerExists(Guid id);
    Task<Product?> GetProduct(Guid id);
    Task<CartItem?> GetItem(Guid customerId, Guid productId);
    Task<List<CartItem>> GetItems(Guid customerId);
    void Add(CartItem item);
    void Remove(CartItem item);
    Task Save();
}

public class CartRepository(AppDbContext context) : ICartRepository
{
    public Task<bool> CustomerExists(Guid id) => context.Customers.AnyAsync(c => c.id == id);
    public Task<Product?> GetProduct(Guid id) => context.Products.FindAsync(id).AsTask();
    public Task<CartItem?> GetItem(Guid customerId, Guid productId) =>
        context.CartItems.FindAsync(customerId, productId).AsTask();
    public Task<List<CartItem>> GetItems(Guid customerId) => context.CartItems
        .AsNoTracking().Include(i => i.product)
        .Where(i => i.customerId == customerId).ToListAsync();
    public void Add(CartItem item) => context.CartItems.Add(item);
    public void Remove(CartItem item) => context.CartItems.Remove(item);
    public async Task Save() => await context.SaveChangesAsync();
}
