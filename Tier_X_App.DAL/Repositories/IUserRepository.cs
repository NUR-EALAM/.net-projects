using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetUsers();
        Task<User?> GetByEmail(string email);
        Task CreateUser(User user);
        Task<bool> TryCreateFirstAdmin(User user);
        Task<User?> GetById(Guid id); 
        Task<IEnumerable<User>> GetEmployees();
        Task UpdateUser(User user);
        Task DeleteUser(Guid id);

    }
}
