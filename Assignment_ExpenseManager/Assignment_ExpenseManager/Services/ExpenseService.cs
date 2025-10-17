using Assignment_ExpenseManager.Dtos;
using Assignment_ExpenseManager.Models;
using Assignment_ExpenseManager.Repositories.Interfaces;
using Assignment_ExpenseManager.Services.TaxCalculators;

namespace Assignment_ExpenseManager.Services
{
    // Service that handles business logic for expenses
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _repository;
        private readonly Dictionary<ExpenseCategory, ITaxCalculator> _calculators;

        public ExpenseService(IExpenseRepository repository, IEnumerable<ITaxCalculator> calculators)
        {
            _repository = repository;
            _calculators = calculators.ToDictionary(GetCategory);
        }

        // Add an expense after computing tax using correct calculator
        public async Task<Expense> AddExpenseAsync(CreateExpenseDto dto)
        {
            var expense = new Expense
            {
                Amount = dto.Amount,
                Date = dto.Date,
                Category = dto.Category,
                Description = dto.Description,
            };

            expense.TaxAmount = _calculators[dto.Category].CalculateTax(expense);

            await _repository.AddAsync(expense);
            return expense;
        }

        // Retrieve all or filtered expenses
        public Task<List<Expense>> GetExpensesAsync(ExpenseCategory? category)
        {
            return category.HasValue ?
                _repository.GetByCategoryAsync(category.Value) :
                _repository.GetAllAsync();
        }

        // Determine calculator type based on concrete class
        private ExpenseCategory GetCategory(ITaxCalculator calc) => calc switch
        {
            TravelTaxCalculator => ExpenseCategory.Travel,
            MealsTaxCalculator => ExpenseCategory.Meals,
            SuppliesTaxCalculator => ExpenseCategory.Supplies,
            OtherTaxCalculator => ExpenseCategory.Other,
            _ => throw new InvalidOperationException("Unknown tax calculator")
        };
    }
}
