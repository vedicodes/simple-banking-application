using Ocelot.DependencyInjection;
using Ocelot.Discovery.Eureka;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile("ocelot.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables();

// Add services to the container.

builder.Services
    .AddOcelot(builder.Configuration)
    .AddEureka();

var app = builder.Build();

await app.UseOcelot();

app.Run();