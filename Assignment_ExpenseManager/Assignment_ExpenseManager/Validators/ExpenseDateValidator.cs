using System.ComponentModel.DataAnnotations;

namespace Assignment_ExpenseManager.Validators
{
    public class ExpenseDateValidator
    {
        public static ValidationResult? DateNotInFuture(DateTime date, ValidationContext context)
        {
            return date > DateTime.Now
                ? new ValidationResult("Date cannot be in the future.")
                : ValidationResult.Success;
        }
    }
}
