using Assignment_ExpenseManager.Models;

namespace Assignment_ExpenseManager.Repositories.Interfaces
{
    public interface IExpenseRepository
    {
        Task<List<Expense>> GetAllAsync();
        Task<List<Expense>> GetByCategoryAsync(ExpenseCategory category);
        Task AddAsync(Expense expense);
    }
}
