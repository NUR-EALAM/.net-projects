using AutoMapper;
using Tier_X_App.BLL.DTOs;
using Tier_X_App.DAL.Model;

namespace Tier_X_App.BLL.Mapper
{
    public class UserMapper : Profile
    {
        public UserMapper()
        {
            // User mappings
            CreateMap<RegisterDto, User>();
            CreateMap<User, UserReadDto>();

            // Product mappings (User Model 1)
            CreateMap<ProductCreateDto, Product>();
            CreateMap<Product, ProductReadDto>()
                .ForMember(dest => dest.sellerEmail,
                    opt => opt.MapFrom(src => src.user != null ? src.user.email : string.Empty));

            // Order mappings (User Model 2)
            CreateMap<OrderCreateDto, Order>();
            CreateMap<Order, OrderReadDto>()
                .ForMember(dest => dest.productName,
                    opt => opt.MapFrom(src => src.product != null ? src.product.name : string.Empty));
        }
    }
}