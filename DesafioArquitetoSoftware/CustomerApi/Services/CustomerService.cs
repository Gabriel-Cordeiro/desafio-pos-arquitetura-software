using System;
using CustomerApi.Models;
using CustomerApi.Repositories;

namespace CustomerApi.Services;

public class CustomerService(ICustomerRepository repository) : ICustomerService
{
    private readonly ICustomerRepository _repository = repository;

    public async Task<IEnumerable<Customer>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Customer?> GetByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<int> GetCountAsync()
    {
        return await _repository.GetCountAsync();
    }

    public async Task<IEnumerable<Customer>> GetByNameAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name must be provided.", nameof(name));
        }

        var normalized = name.Trim();
        return await _repository.GetByNameAsync(normalized);
    }

    public async Task<Customer> CreateAsync(Customer customer)
    {
        customer.Id = customer.Id == Guid.Empty ? Guid.NewGuid() : customer.Id;
        await _repository.AddAsync(customer);
        await _repository.SaveChangesAsync();
        return customer;
    }

    public async Task<bool> UpdateAsync(Guid id, Customer customer)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return false;
        }

        existing.Name = customer.Name;
        existing.Email = customer.Email;
        existing.PhoneNumber = customer.PhoneNumber;

        _repository.Update(existing);
        await _repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return false;
        }

        _repository.Remove(existing);
        await _repository.SaveChangesAsync();
        return true;
    }
}
