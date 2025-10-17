using Assignment_ExpenseManager.Models;

namespace Assignment_ExpenseManager.Services.TaxCalculators
{
    public class MealsTaxCalculator : ITaxCalculator
    {
        public decimal CalculateTax(Expense expense)
        {
            if (expense.Amount < 20) return 0;

            decimal rate = expense.Date.Month == 12 ? 0.12m :
                           expense.Description.ToLower().Contains("lunch") ? 0.07m :
                           0.10m;

            return Math.Round(expense.Amount * rate, 2);
        }
    }
}
