using CustomerManagement.Clients;
using CustomerManagement.Repositories;
using CustomerManagement.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddHttpClient<IAccountServiceClient, AccountServiceClient>(client => 
{
    var baseUrl = builder.Configuration["AccountService:BaseUrl"] ?? throw new InvalidOperationException("AccountService:BaseUrl is not configured");
    client.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
