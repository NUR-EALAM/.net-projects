using Microsoft.Extensions.DependencyInjection;
using Tier_X_App.BLL.Mapper;
using Tier_X_App.BLL.Services;
using Tier_X_App.DAL;

namespace Tier_X_App.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services, string connectionString)
        {
            services.AddDataAccess(connectionString);
            services.AddAutoMapper(cfg => { }, typeof(UserMapper).Assembly);
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IStoreService, StoreService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<ICartService, CartService>();
            return services;
        }
    }
}
