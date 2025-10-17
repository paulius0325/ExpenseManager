using Assignment_ExpenseManager.Models;

namespace Assignment_ExpenseManager.Services.TaxCalculators
{
    public class SuppliesTaxCalculator : ITaxCalculator
    {
        public decimal CalculateTax(Expense expense)
        {
            string desc = expense.Description.ToLower();
            decimal rate = desc.Contains("bulk") ? 0.04m :
                            desc.Contains("office") ? 0.06m : 0.05m;

            return Math.Round(Math.Min(expense.Amount * rate, 30), 2);
        }
    }
}
