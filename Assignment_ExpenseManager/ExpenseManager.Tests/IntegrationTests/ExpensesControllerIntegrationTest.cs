using Assignment_ExpenseManager.Dtos;
using Assignment_ExpenseManager.Models;
using Assignment_ExpenseManager.Repositories.InMemory;
using Assignment_ExpenseManager.Repositories.Interfaces;
using Assignment_ExpenseManager.Services;
using Assignment_ExpenseManager.Services.TaxCalculators;
using ExpenseManager.Tests.TestsDtos;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ExpenseManager.Tests.IntegrationTests
{
    // Integration test using real HTTP pipeline against the API
    public class ExpensesControllerIntegrationTest : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public ExpensesControllerIntegrationTest(WebApplicationFactory<Program> factory)
        {
            // Customize test DI container by swapping real services for in-memory versions
            var _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Replace repositories and services with test implementations
                    services.RemoveAll<IExpenseRepository>();
                    services.RemoveAll<IExpenseService>();
                    services.RemoveAll<ITaxCalculator>();

                    // Register in-memory repository for testing
                    services.AddSingleton<InMemoryExpenseRepository>();
                    services.AddSingleton<IExpenseRepository>(sp => sp.GetRequiredService<InMemoryExpenseRepository>());

                    // Register all tax calculators
                    services.AddSingleton<ITaxCalculator, TravelTaxCalculator>();
                    services.AddSingleton<ITaxCalculator, MealsTaxCalculator>();
                    services.AddSingleton<ITaxCalculator, SuppliesTaxCalculator>();
                    services.AddSingleton<ITaxCalculator, OtherTaxCalculator>();

                    services.AddScoped<IExpenseService, ExpenseService>();
                });
            });

            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task CreateExpense_ThenRetrieveIt_Success()
        {
            // Arrange: Create a valid expense DTO
            var dto = new CreateExpenseDto
            {
                Amount = 150,
                Date = DateTime.UtcNow,
                Category = ExpenseCategory.Meals,
                Description = "team lunch"
            };

            // Send POST request to create the expense
            var jsonOptions = new JsonSerializerOptions
            {
                Converters = { new JsonStringEnumConverter() },
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var postResponse = await _client.PostAsJsonAsync("/api/expenses", dto, jsonOptions);

            // Debug: Log response status and body
            Console.WriteLine($"POST StatusCode: {postResponse.StatusCode}");
            var postBody = await postResponse.Content.ReadAsStringAsync();
            Console.WriteLine($"POST Response: {postBody}");

            // Assert: POST must succeed
            postResponse.EnsureSuccessStatusCode();

            // Act: GET request to retrieve expenses by category
            var getResponse = await _client.GetAsync("/api/expenses?category=Meals");
            getResponse.EnsureSuccessStatusCode();

            // Deserialize response into test-only DTO
            var testExpenses = await getResponse.Content.ReadFromJsonAsync<List<TestExpenseDto>>();

            // Assert: Response should contain at least one matching expense
            Assert.NotNull(testExpenses);
            Assert.NotEmpty(testExpenses);

            // Debug: Output each returned expense
            foreach (var e in testExpenses!)
            {
                Console.WriteLine($"Returned: Desc={e.Description}, Category={e.Category}, Amount={e.Amount}, Date={e.Date}");
            }

            // Assert: Check that the created expense is in the response
            Assert.Contains(testExpenses, e => e.Description == "team lunch" && e.Category == "Meals");
        }
    }
}
