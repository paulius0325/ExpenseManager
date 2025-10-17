using Assignment_ExpenseManager.Models;
using Assignment_ExpenseManager.Validators;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Assignment_ExpenseManager.Dtos
{
    public class CreateExpenseDto
    {
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        [Required]
        [CustomValidation(typeof(ExpenseDateValidator), nameof(ExpenseDateValidator.DateNotInFuture))]
        public DateTime Date { get; set; }

        [Required]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ExpenseCategory Category { get; set; }

        [Required]
        [StringLength(200, ErrorMessage = "Description is too long.")]
        public string Description { get; set; } = string.Empty;
    }
}
