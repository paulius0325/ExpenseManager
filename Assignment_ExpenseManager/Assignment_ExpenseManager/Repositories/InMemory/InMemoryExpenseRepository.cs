using Assignment_ExpenseManager.Models;
using Assignment_ExpenseManager.Repositories.Interfaces;

namespace Assignment_ExpenseManager.Repositories.InMemory
{
    public class InMemoryExpenseRepository : IExpenseRepository
    {
        private readonly List<Expense> _expenses = new();

        public Task<List<Expense>> GetAllAsync() => Task.FromResult(_expenses);

        public Task<List<Expense>> GetByCategoryAsync(ExpenseCategory category) =>
            Task.FromResult(_expenses.Where(e => e.Category == category).ToList());

        public Task AddAsync(Expense expense)
        {
            _expenses.Add(expense);
            return Task.CompletedTask;
        }
    }
}
