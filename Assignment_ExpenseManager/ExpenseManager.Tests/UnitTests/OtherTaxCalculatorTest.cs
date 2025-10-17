using Assignment_ExpenseManager.Models;
using Assignment_ExpenseManager.Services.TaxCalculators;


namespace ExpenseManager.Tests.UnitTests
{
    public class OtherTaxCalculatorTest
    {
        private readonly OtherTaxCalculator _calculator = new();

        [Fact]
        public void CalculateTax_CharityAfter6PM_ShouldReturnZero()
        {
            var expense = new Expense
            {
                Amount = 100,
                Date = new DateTime(2025, 8, 1, 19, 0, 0), // 7 PM
                Description = "donation to charity",
                Category = ExpenseCategory.Other
            };

            var tax = _calculator.CalculateTax(expense);
            Assert.Equal(0m, tax);
        }
    }
}
