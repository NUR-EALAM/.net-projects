using Tier_X_App.BLL.DTOs;
using Tier_X_App.DAL.Model;
using Tier_X_App.DAL.Repositories;

namespace Tier_X_App.BLL.Services;

public interface ICustomerService
{
    Task<List<CustomerReadDto>> GetAll();
    Task<CustomerReadDto?> GetById(Guid id);
    Task<CustomerReadDto> Create(CustomerWriteDto dto);
    Task<CustomerReadDto?> Update(Guid id, CustomerWriteDto dto);
    Task<bool> Delete(Guid id);
}

public class CustomerService(ICustomerRepository repository) : ICustomerService
{
    private static CustomerReadDto Map(Customer c) => new() { id = c.id, name = c.name, email = c.email };

    public async Task<List<CustomerReadDto>> GetAll() => (await repository.GetAll()).Select(Map).ToList();
    public async Task<CustomerReadDto?> GetById(Guid id)
    {
        var c = await repository.GetById(id);
        return c == null ? null : Map(c);
    }
    public async Task<CustomerReadDto> Create(CustomerWriteDto dto)
    {
        var c = new Customer { id = Guid.NewGuid(), name = dto.name, email = dto.email };
        await repository.Add(c);
        return Map(c);
    }
    public async Task<CustomerReadDto?> Update(Guid id, CustomerWriteDto dto)
    {
        var c = await repository.GetById(id);
        if (c == null) return null;
        c.name = dto.name;
        c.email = dto.email;
        await repository.Save();
        return Map(c);
    }
    public async Task<bool> Delete(Guid id)
    {
        var c = await repository.GetById(id);
        if (c == null) return false;
        await repository.Delete(c);
        return true;
    }
}
