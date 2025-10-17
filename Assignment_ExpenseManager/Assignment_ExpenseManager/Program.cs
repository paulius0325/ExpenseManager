using Assignment_ExpenseManager.Middleware;
using Assignment_ExpenseManager.Models;
using Assignment_ExpenseManager.Repositories.InMemory;
using Assignment_ExpenseManager.Repositories.Interfaces;
using Assignment_ExpenseManager.Services;
using Assignment_ExpenseManager.Services.TaxCalculators;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;

public partial class Program // Partial class used to support integration testing
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add Swagger/OpenAPI support for API documentation
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.UseInlineDefinitionsForEnums();

            // Configure enum serialization in Swagger to use string values
            options.MapType<ExpenseCategory>(() => new OpenApiSchema
            {
                Type = "string",
                Enum = Enum.GetNames(typeof(ExpenseCategory))
                           .Select(name => new OpenApiString(name))
                           .Cast<IOpenApiAny>()
                           .ToList()
            });
        });

        // Register in-memory repository for storing expenses (no DB)
        builder.Services.AddSingleton<IExpenseRepository, InMemoryExpenseRepository>();

        // Register the expense service with scoped lifetime (per-request)
        builder.Services.AddScoped<IExpenseService, ExpenseService>();

        // Register all tax calculators used for computing tax amounts
        builder.Services.AddSingleton<ITaxCalculator, TravelTaxCalculator>();
        builder.Services.AddSingleton<ITaxCalculator, MealsTaxCalculator>();
        builder.Services.AddSingleton<ITaxCalculator, SuppliesTaxCalculator>();
        builder.Services.AddSingleton<ITaxCalculator, OtherTaxCalculator>();

        // Register controllers and configure enum serialization as strings in JSON
        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        // Enable CORS to allow frontend (e.g., React on localhost:3000) to call the API
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowReactApp", policy =>
            {
                policy.WithOrigins("https://localhost:3000")
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        // Build the application
        var app = builder.Build();

        // Enable Swagger UI in development mode only
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        // Enable CORS using the previously defined policy
        app.UseCors("AllowReactApp");

        // Register custom middleware for catching unhandled exceptions globally
        app.UseMiddleware<UnhandledExceptionMiddleware>();

        // Force HTTPS redirection (security best practice)
        app.UseHttpsRedirection();

        // Map controller routes (e.g., /api/expenses)
        app.MapControllers();

        // Start the application
        app.Run();
    }
}


