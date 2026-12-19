using Tier_X_App.BLL.DTOs;

namespace Tier_X_App.BLL.Services
{
    public interface IStoreService
    {
        Task<IEnumerable<ProductReadDto>> GetProducts();
        Task<ProductReadDto> CreateProduct(Guid userId, ProductCreateDto dto);
        Task<IEnumerable<OrderReadDto>> GetMyOrders(Guid userId);
        Task<OrderReadDto> PlaceOrder(Guid userId, OrderCreateDto dto);
    }
}