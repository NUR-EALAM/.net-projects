using Tier_X_App.BLL.DTOs;
using Tier_X_App.DAL.Model;
using Tier_X_App.DAL.Repositories;

namespace Tier_X_App.BLL.Services;

public interface ICartService
{
    Task<List<CartItemDto>> Get(Guid customerId);
    Task<List<CartItemDto>> Add(Guid customerId, Guid productId, int quantity);
    Task<List<CartItemDto>> Update(Guid customerId, Guid productId, int quantity);
    Task Delete(Guid customerId, Guid productId);
}

public class CartService(ICartRepository repository) : ICartService
{
    private async Task RequireCustomer(Guid id)
    {
        if (!await repository.CustomerExists(id)) throw new KeyNotFoundException("Customer not found.");
    }

    public async Task<List<CartItemDto>> Get(Guid customerId)
    {
        await RequireCustomer(customerId);
        return (await repository.GetItems(customerId)).Select(i => new CartItemDto
        {
            productId = i.productId, productName = i.product.name, price = i.product.price,
            quantity = i.quantity, subtotal = i.product.price * i.quantity
        }).ToList();
    }

    public async Task<List<CartItemDto>> Add(Guid customerId, Guid productId, int quantity)
    {
        await RequireCustomer(customerId);
        var product = await repository.GetProduct(productId) ?? throw new KeyNotFoundException("Product not found.");
        var item = await repository.GetItem(customerId, productId);
        var next = (long)(item?.quantity ?? 0) + quantity;
        if (quantity < 1 || next > product.stock) throw new ArgumentException("Quantity exceeds available stock or is invalid.");
        if (item == null) repository.Add(new CartItem { customerId = customerId, productId = productId, quantity = quantity });
        else item.quantity = (int)next;
        await repository.Save();
        return await Get(customerId);
    }

    public async Task<List<CartItemDto>> Update(Guid customerId, Guid productId, int quantity)
    {
        await RequireCustomer(customerId);
        var item = await repository.GetItem(customerId, productId) ?? throw new KeyNotFoundException("Cart item not found.");
        var product = await repository.GetProduct(productId) ?? throw new KeyNotFoundException("Product not found.");
        if (quantity < 1 || quantity > product.stock) throw new ArgumentException("Quantity exceeds available stock or is invalid.");
        item.quantity = quantity;
        await repository.Save();
        return await Get(customerId);
    }

    public async Task Delete(Guid customerId, Guid productId)
    {
        await RequireCustomer(customerId);
        var item = await repository.GetItem(customerId, productId) ?? throw new KeyNotFoundException("Cart item not found.");
        repository.Remove(item);
        await repository.Save();
    }
}
