using Assignment_ExpenseManager.Dtos;
using Assignment_ExpenseManager.Models;

namespace Assignment_ExpenseManager.Services
{
    public interface IExpenseService
    {
        Task<Expense> AddExpenseAsync(CreateExpenseDto dto);
        Task<List<Expense>> GetExpensesAsync(ExpenseCategory? category);
    }
}
