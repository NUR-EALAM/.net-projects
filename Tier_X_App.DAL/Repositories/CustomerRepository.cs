using Microsoft.EntityFrameworkCore;
using Tier_X_App.DAL.EF;
using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.Repositories;

public interface ICustomerRepository
{
    Task<List<Customer>> GetAll();
    Task<Customer?> GetById(Guid id);
    Task Add(Customer customer);
    Task Save();
    Task Delete(Customer customer);
}

public class CustomerRepository(AppDbContext context) : ICustomerRepository
{
    public Task<List<Customer>> GetAll() => context.Customers.AsNoTracking().ToListAsync();
    public Task<Customer?> GetById(Guid id) => context.Customers.FindAsync(id).AsTask();
    public async Task Add(Customer customer)
    {
        context.Customers.Add(customer);
        await context.SaveChangesAsync();
    }
    public async Task Save() => await context.SaveChangesAsync();
    public async Task Delete(Customer customer)
    {
        context.Customers.Remove(customer);
        await context.SaveChangesAsync();
    }
}
