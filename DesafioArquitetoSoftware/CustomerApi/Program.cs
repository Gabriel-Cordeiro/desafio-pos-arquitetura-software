using CustomerApi.Models;
using CustomerApi.Repositories;
using CustomerApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CustomerContext>(options =>
    options.UseInMemoryDatabase("CustomersDb"));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();
});
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var service = scope.ServiceProvider.GetRequiredService<ICustomerService>();
    await SeedDataAsync(service);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

await app.RunAsync();

static async Task SeedDataAsync(ICustomerService service)
{
    if (await service.GetCountAsync() > 0)
    {
        return;
    }

    var seedCustomers = new[]
    {
        new Customer { Name = "Ana Souza", Email = "ana@example.com", PhoneNumber = "11999999999" },
        new Customer { Name = "Bruno Lima", Email = "bruno@example.com", PhoneNumber = "21988888888" },
        new Customer { Name = "Gabriel Cordeiro", Email = "gabriel@example.com", PhoneNumber = "1166666666" },
        new Customer { Name = "Helena Moraes", Email = "helena@example.com", PhoneNumber = "31977777777" },
        new Customer { Name = "Lucas Ferreira", Email = "lucas@example.com", PhoneNumber = "41966666666" },
        new Customer { Name = "Marina Silva", Email = "marina@example.com", PhoneNumber = "51955555555" }
    };

    foreach (var customer in seedCustomers)
    {
        await service.CreateAsync(customer);
    }
}
