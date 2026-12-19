using Tier_X_App.BLL.DTOs;

namespace Tier_X_App.BLL.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserReadDto>> GetUsers();
        Task<UserReadDto> Register(RegisterDto dto);
        Task<UserReadDto?> Login(LoginDto dto);
        Task<IEnumerable<UserReadDto>> GetEmployees();
        Task<UserReadDto> CreateEmployee(CreateEmployeeDto dto);
        Task<UserReadDto?> GetEmployee(Guid id);
        Task<UserReadDto?> UpdateEmployee(Guid id, UpdateEmployeeDto dto);
        Task<bool> DeleteEmployee(Guid id);
    }
}
