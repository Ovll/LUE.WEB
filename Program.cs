using System.Text.Json.Serialization; // Required for JsonStringEnumConverter
using LUE.Web.Data; // Required for AppDbContext
using LUE.Web.Repositories; // Required for your repository interfaces and implementations
using LUE.Web.Services; // Required for your service interfaces and implementations
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// --- Configure Services ---

// Add CORS services to the container.
// This policy allows requests from a specific origin (http://127.0.0.1:5500),
// which is common for local development when your frontend is served from a different port.
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        name: "AllowSpecificOrigin",
        policy =>
        {
            policy
                .WithOrigins("http://127.0.0.1:5500") // Specify the allowed origin of your frontend
                .AllowAnyHeader() // Allows all headers in the request
                .AllowAnyMethod(); // Allows all HTTP methods (GET, POST, PUT, DELETE, etc.)
        }
    );
});

// Add controllers to the services collection.
// .AddJsonOptions configures JSON serialization settings.
// JsonStringEnumConverter ensures that enums are serialized as their string names
// (e.g., "Diesel" instead of 0) in API responses.
builder
    .Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Configure DbContext for SQL Server.
// It reads the connection string named "DefaultConnection" from your appsettings.json file.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// --- Dependency Injection Registrations ---
// This section registers your interfaces with their concrete implementations.
// AddScoped means a new instance is created once per client request (HTTP request).

// Configure Dependency Injection for Repositories
// Each interface (e.g., IProductRepository) is mapped to its concrete implementation (ProductRepository).
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Configure Dependency Injection for Services
// Similarly, service interfaces are mapped to their implementations.
// IProductTypeService is registered as Singleton, meaning a single instance
// is created and reused throughout the application's lifetime.
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddSingleton<IProductTypeService, ProductTypeService>();

// Add API Explorer services, required for Swagger.
builder.Services.AddEndpointsApiExplorer();

// Configure Swagger for API documentation and testing.
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "LUE.Web API", Version = "v1" });
});

// --- Build the Application ---
var app = builder.Build();

// --- Configure the HTTP Request Pipeline ---

// Configure the HTTP request pipeline based on the environment.
// In Development environment, enable Swagger UI.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // Enables the Swagger middleware
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "LUE.Web API v1"); // Specifies the Swagger JSON endpoint
    });
}

// Redirects HTTP requests to HTTPS.
app.UseHttpsRedirection();

// Use the CORS policy defined above.
app.UseCors("AllowSpecificOrigin");

// Enables authorization middleware.
app.UseAuthorization();

// Maps controller routes to endpoints.
app.MapControllers();

// Runs the application.
app.Run();
