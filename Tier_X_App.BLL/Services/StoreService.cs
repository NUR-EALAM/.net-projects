using AutoMapper;
using Tier_X_App.BLL.DTOs;
using Tier_X_App.DAL.Model;
using Tier_X_App.DAL.Repositories;

namespace Tier_X_App.BLL.Services
{
    public class StoreService : IStoreService
    {
        private readonly IStoreRepository _repo;
        private readonly IMapper _mapper;

        public StoreService(IStoreRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductReadDto>> GetProducts()
        {
            var products = await _repo.GetProducts();
            return _mapper.Map<IEnumerable<ProductReadDto>>(products);
        }

        public async Task<ProductReadDto> CreateProduct(Guid userId, ProductCreateDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            product.id = Guid.NewGuid();
            product.userId = userId;

            await _repo.CreateProduct(product);
            return _mapper.Map<ProductReadDto>(product);
        }

        public async Task<IEnumerable<OrderReadDto>> GetMyOrders(Guid userId)
        {
            var orders = await _repo.GetOrdersByUser(userId);
            return _mapper.Map<IEnumerable<OrderReadDto>>(orders);
        }

        public async Task<OrderReadDto> PlaceOrder(Guid userId, OrderCreateDto dto)
        {
            var result = await _repo.PlaceOrder(userId, dto.productId, dto.quantity, dto.shippingAddress);
            return result.Status switch
            {
                OrderPlacementStatus.Placed when result.Order is not null => _mapper.Map<OrderReadDto>(result.Order),
                OrderPlacementStatus.ProductNotFound => throw new KeyNotFoundException("Product not found."),
                OrderPlacementStatus.InsufficientStock => throw new InvalidOperationException("Insufficient stock."),
                _ => throw new InvalidOperationException("Order could not be placed.")
            };
        }
    }
}
