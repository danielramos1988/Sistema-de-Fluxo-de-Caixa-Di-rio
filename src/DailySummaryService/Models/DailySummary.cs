namespace DailySummaryService.Models
{
    public class DailySummary
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateOnly Date { get; set; }
        public decimal Total { get; set; }
        public int TransactionsCount { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public record TransactionCreatedEvent(Guid Id, DateOnly Date, decimal Amount, int Type);
}
