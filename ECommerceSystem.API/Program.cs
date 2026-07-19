using ECommerceSystem.API.Middleware;
using ECommerceSystem.Application; // Add this using directive 
using ECommerceSystem.Infrastructure; // Add this using directive for infrastructure extension methods

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// 1. Register the native .NET OpenAPI services
builder.Services.AddOpenApi();

// Register your Application Layer Services (MediatR, etc.)
builder.Services.AddApplicationServices(); 
builder.Services.AddInfrastructureServices(builder.Configuration); // Add this line to register infrastructure services

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // 👈 Your Angular development URL
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AllowAngularApp"); // 👈 MUST sit right before routing/controllers!
// Enable our custom global error catching layer
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 2. Map the OpenAPI JSON endpoint in the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();