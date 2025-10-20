using CustomerApi.Models;

namespace CustomerApi.Repositories;

public interface ICustomerRepository
{
    Task<IEnumerable<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(Guid id);
    Task<int> GetCountAsync();
    Task<IEnumerable<Customer>> GetByNameAsync(string normalizedName);
    Task AddAsync(Customer customer);
    Task SaveChangesAsync();
    void Update(Customer customer);
    void Remove(Customer customer);
}
