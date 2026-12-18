using CustomerManagement.Clients;
using CustomerManagement.Handlers;
using CustomerManagement.Repositories;
using CustomerManagement.Services;
using Steeltoe.Discovery.Eureka;
using Steeltoe.Discovery.HttpClients;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddEurekaDiscoveryClient();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddHttpClient<IAccountServiceClient, AccountServiceClient>(client => 
{
    var baseUrl = builder.Configuration["AccountService:BaseUrl"] ?? throw new InvalidOperationException("AccountService:BaseUrl is not configured");
    client.BaseAddress = new Uri(baseUrl);
}).AddServiceDiscovery();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseAuthorization();

app.MapControllers();

// Simple health & info endpoint
app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));
app.MapGet("/info", () => Results.Ok(new
{
    app = "customermanagement",
    version = "1.0.0"
}));

app.Run();
