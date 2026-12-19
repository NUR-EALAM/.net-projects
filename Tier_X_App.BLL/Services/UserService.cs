using AutoMapper;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;
using Tier_X_App.BLL.DTOs;
using Tier_X_App.DAL.Model;
using Tier_X_App.DAL.Repositories;

namespace Tier_X_App.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public UserService(IUserRepository repo, IMapper mapper, IConfiguration configuration)
        {
            _repo = repo;
            _mapper = mapper;
            _configuration = configuration;
        }

        public async Task<IEnumerable<UserReadDto>> GetUsers()
        {
            var users = await _repo.GetUsers();
            return _mapper.Map<IEnumerable<UserReadDto>>(users);
        }

        public async Task<UserReadDto> Register(RegisterDto dto)
        {
            var existing = await _repo.GetByEmail(dto.email);
            if (existing != null)
            {
                throw new InvalidOperationException("Email already exists.");
            }

            var user = _mapper.Map<User>(dto);
            user.id = Guid.NewGuid();
            user.password = BCrypt.Net.BCrypt.HashPassword(dto.password);
            // Public signup is always a customer unless an explicit bootstrap
            // key is supplied. Never silently downgrade a failed admin setup.
            user.role = "Customer";
            if (!string.IsNullOrWhiteSpace(dto.adminBootstrapKey))
            {
                if (!HasValidAdminBootstrapKey(dto.adminBootstrapKey))
                {
                    throw new InvalidOperationException("The first admin setup key is invalid or not configured.");
                }

                user.role = "Admin";
                if (!await _repo.TryCreateFirstAdmin(user))
                {
                    throw new InvalidOperationException("An administrator account already exists. Sign in to that account; the first-admin setup key can only be used once.");
                }
            }
            else
            {
                await _repo.CreateUser(user);
            }
            return _mapper.Map<UserReadDto>(user);
        }

        private bool HasValidAdminBootstrapKey(string? suppliedKey)
        {
            var configuredKey = _configuration["AdminBootstrap:Key"];
            if (string.IsNullOrEmpty(configuredKey) || string.IsNullOrEmpty(suppliedKey)) return false;

            var expected = Encoding.UTF8.GetBytes(configuredKey);
            var supplied = Encoding.UTF8.GetBytes(suppliedKey);
            return expected.Length == supplied.Length && CryptographicOperations.FixedTimeEquals(expected, supplied);
        }

        public async Task<UserReadDto?> Login(LoginDto dto)
        {
            var user = await _repo.GetByEmail(dto.email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.password, user.password))
            {
                return null;
            }

            return _mapper.Map<UserReadDto>(user);
        }
        public async Task<IEnumerable<UserReadDto>> GetEmployees()
        {
            var employees = await _repo.GetEmployees();
            return _mapper.Map<IEnumerable<UserReadDto>>(employees);
        }
        public async Task<UserReadDto> CreateEmployee(CreateEmployeeDto dto)
        {
            var existing = await _repo.GetByEmail(dto.email);
            if(existing != null)
                throw new InvalidOperationException("email already exists.");
            var Employee = new User
            {
                id=Guid.NewGuid(),
                email = dto.email,
                password = BCrypt.Net.BCrypt.HashPassword(dto.password),
                role = "Employee"
            };
            await _repo.CreateUser(Employee);
            return _mapper.Map<UserReadDto>(Employee);
        }
        public async Task<UserReadDto?> GetEmployee(Guid id)
        {
            var employee = await _repo.GetById(id);
            if (employee == null || employee.role != "Employee" && employee.role != "Admin" )
                return null;
            return _mapper.Map<UserReadDto>(employee);
        }
        public async Task<UserReadDto?> UpdateEmployee(Guid id, UpdateEmployeeDto dto)
        {
            var employee = await _repo.GetById(id);
            if (employee == null || employee.role != "Employee")
                return null;

            var emailOwner = await _repo.GetByEmail(dto.email);
            if (emailOwner != null && emailOwner.id!= id)
                throw new InvalidOperationException("Email already exists");
            if (!BCrypt.Net.BCrypt.Verify(dto.password, employee.password))
                throw new UnauthorizedAccessException("Current password is incorrect.");
            employee.email = dto.email;
            if (!string.IsNullOrWhiteSpace(dto.newPassword))
                employee.password = BCrypt.Net.BCrypt.HashPassword(dto.newPassword);

            await _repo.UpdateUser(employee);
            return _mapper.Map<UserReadDto>(employee);
        }
        public async Task<bool>DeleteEmployee(Guid id)
        {
            var employee = await _repo.GetById(id);
            if(employee == null || employee.role!= "Employee")
                return false;

            await _repo.DeleteUser(employee.id);
            return true;
        }
    }
}
