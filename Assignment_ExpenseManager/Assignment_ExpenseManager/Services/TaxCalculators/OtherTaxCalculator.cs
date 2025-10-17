using Assignment_ExpenseManager.Models;

namespace Assignment_ExpenseManager.Services.TaxCalculators
{
    public class OtherTaxCalculator : ITaxCalculator
    {
        public decimal CalculateTax(Expense expense)
        {
            if (expense.Description.ToLower().Contains("charity"))
                return 0;

            decimal tax = expense.Amount * 0.12m;
            if (expense.Amount < 50)
                tax = Math.Max(tax, 2);

            if (expense.Date.TimeOfDay > new TimeSpan(18, 0, 0))
                tax += 3;

            return Math.Round(tax, 2);
        }
    }
}
