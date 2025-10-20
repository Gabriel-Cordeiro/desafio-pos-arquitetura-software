using CustomerApi.Models;

namespace CustomerApi.Services;

public interface ICustomerService
{
    Task<IEnumerable<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(Guid id);
    Task<int> GetCountAsync();
    Task<IEnumerable<Customer>> GetByNameAsync(string name);
    Task<Customer> CreateAsync(Customer customer);
    Task<bool> UpdateAsync(Guid id, Customer customer);
    Task<bool> DeleteAsync(Guid id);
}
