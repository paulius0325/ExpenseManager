using Assignment_ExpenseManager.Models;
using Assignment_ExpenseManager.Services.TaxCalculators;


namespace ExpenseManager.Tests.UnitTests
{
    public class MealsTaxCalculatorTest
    {
        private readonly MealsTaxCalculator _calculator = new();

        [Fact]
        public void CalculateTax_LunchUnder20_ShouldReturnZero()
        {
            var expense = new Expense
            {
                Amount = 15,
                Date = new DateTime(2025, 6, 10),
                Description = "lunch with client",
                Category = ExpenseCategory.Meals
            };

            var tax = _calculator.CalculateTax(expense);
            Assert.Equal(0m, tax);
        }
    }
}
