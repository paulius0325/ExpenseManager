using Assignment_ExpenseManager.Models;

namespace Assignment_ExpenseManager.Services.TaxCalculators
{
    public class TravelTaxCalculator : ITaxCalculator
    {
        public decimal CalculateTax(Expense expense)
        {
            decimal rate = expense.Description.ToLower().Contains("domestic") ? 0.06m : 0.08m;
            decimal tax = expense.Amount * rate;

            if (expense.Amount > 1000)
                tax = Math.Min(tax, 75);

            if (expense.Date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
                tax += 5;

            return Math.Round(tax, 2);
        }
    }
}
