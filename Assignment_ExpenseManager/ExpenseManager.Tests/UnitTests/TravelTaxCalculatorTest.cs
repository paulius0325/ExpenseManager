using Assignment_ExpenseManager.Models;
using Assignment_ExpenseManager.Services.TaxCalculators;

namespace ExpenseManager.Tests.UnitTests
{
    public class TravelTaxCalculatorTest
    {
        private readonly TravelTaxCalculator _calculator = new();

        // Unit test for Travel tax rules
        [Fact]
        public void CalculateTax_DomesticTravelWithWeekendAndCap_ShouldApplyAllRules()
        {
            var expense = new Expense
            {
                Amount = 2000,
                Date = new DateTime(2025, 8, 2), // Saturday
                Description = "domestic flight",
                Category = ExpenseCategory.Travel
            };

            var tax = _calculator.CalculateTax(expense);

            // Capped at 75 + 5 weekend surcharge = 80
            Assert.Equal(80m, tax);
        }
    }
}
