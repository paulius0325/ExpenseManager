using Assignment_ExpenseManager.Models;

namespace Assignment_ExpenseManager.Services.TaxCalculators
{
    public interface ITaxCalculator
    {
        decimal CalculateTax(Expense expense);
    }
}
