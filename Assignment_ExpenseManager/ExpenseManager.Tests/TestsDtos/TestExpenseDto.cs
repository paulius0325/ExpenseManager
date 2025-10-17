namespace ExpenseManager.Tests.TestsDtos
{
    public class TestExpenseDto
    {
        public Guid Id { get; set; }

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        public string Category { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}
