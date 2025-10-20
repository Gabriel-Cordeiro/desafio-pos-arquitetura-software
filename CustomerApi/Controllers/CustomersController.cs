using System.Linq;
using CustomerApi.Models;
using CustomerApi.Services;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace CustomerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController(ICustomerService service) : ControllerBase
{
    private readonly ICustomerService _service = service;

    [HttpGet]
    [SwaggerOperation(Summary = "List customers", Description = "Returns the complete list of customers registered in the API.")]
    public async Task<ActionResult<IEnumerable<Customer>>> GetAllAsync()
    {
        var customers = await _service.GetAllAsync();
        return Ok(customers);
    }

    [HttpGet("{id:guid}", Name = "GetCustomerById")]
    [SwaggerOperation(Summary = "Get customer by id", Description = "Returns the customer that matches the informed identifier.")]
    public async Task<ActionResult<Customer>> GetByIdAsync(Guid id)
    {
        var customer = await _service.GetByIdAsync(id);
        return customer is null ? NotFound() : Ok(customer);
    }

    [HttpGet("count")]
    [SwaggerOperation(Summary = "Get customer count", Description = "Returns the total number of customers stored in the database.")]
    public async Task<ActionResult<int>> GetCountAsync()
    {
        var count = await _service.GetCountAsync();
        return Ok(count);
    }

    [HttpGet("by-name/{name}")]
    [SwaggerOperation(Summary = "Find customers by name", Description = "Performs an exact match search for customers using the provided name.")]
    public async Task<ActionResult<IEnumerable<Customer>>> GetByNameAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return BadRequest("Name must be provided.");
        }

        var customers = await _service.GetByNameAsync(name.Trim());

        return customers.Any() ? Ok(customers) : NotFound();
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create customer", Description = "Creates a new customer and returns the created resource.")]
    public async Task<ActionResult<Customer>> CreateAsync(Customer customer)
    {
        var created = await _service.CreateAsync(customer);

        return CreatedAtRoute("GetCustomerById", new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [SwaggerOperation(Summary = "Update customer", Description = "Updates the customer data that matches the provided identifier.")]
    public async Task<ActionResult> UpdateAsync(Guid id, Customer updatedCustomer)
    {
        if (id != updatedCustomer.Id && updatedCustomer.Id != Guid.Empty)
            return BadRequest("Body id does not match route id.");

        var updated = await _service.UpdateAsync(id, updatedCustomer);
        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [SwaggerOperation(Summary = "Delete customer", Description = "Removes the customer that matches the provided identifier.")]
    public async Task<ActionResult> DeleteAsync(Guid id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
