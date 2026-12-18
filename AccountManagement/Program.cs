using AccountManagement.Clients;
using AccountManagement.Handlers;
using AccountManagement.Repositories;
using AccountManagement.Services;
using Steeltoe.Discovery.Eureka;
using Steeltoe.Discovery.HttpClients;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddEurekaDiscoveryClient();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IAccountService, AccountService>();

builder.Services.AddHttpClient<ICustomerServiceClient, CustomerServiceClient>(client => 
{
    var baseUrl = builder.Configuration["CustomerService:BaseUrl"] ?? throw new InvalidOperationException("CustomerService:BaseUrl is not configured");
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
    app = "accountmanagement",
    version = "1.0.0"
}));

app.Run();
