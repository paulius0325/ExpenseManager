using Assignment_ExpenseManager.Dtos;
using Assignment_ExpenseManager.Models;
using Assignment_ExpenseManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace Assignment_ExpenseManager.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController : ControllerBase
    {
        private readonly IExpenseService _service;
        private readonly ILogger<ExpensesController> _logger;

        public ExpensesController(IExpenseService service, ILogger<ExpensesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // POST: api/expenses
        // Creates a new expense after calculating the appropriate tax.
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateExpenseDto dto)
        {
            _logger.LogInformation("Create expense request received: {@Expense}", dto);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for expense creation.");
                return BadRequest(ModelState);
            }

            try
            {
                var created = await _service.AddExpenseAsync(dto);

                _logger.LogInformation("Expense created: {@Expense}", created);

                return Created("", created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating expense");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred." });
            }
        }

        // GET: api/expenses?category=Travel
        // Retrieves all expenses or filters them by category.
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll([FromQuery] ExpenseCategory? category)
        {
            _logger.LogInformation("Fetching expenses with category filter: {Category}", category);

            try
            {
                var expenses = await _service.GetExpensesAsync(category);

                _logger.LogInformation("Retrieved {Count} expenses.", expenses.Count);

                return Ok(expenses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving expenses");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unexpected error occurred." });
            }
        }
    }
}
