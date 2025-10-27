namespace TransactionsService.Models
{
    public enum TransactionType { Debit = -1, Credit = 1 }

    public class Transaction
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateOnly Date { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public record TransactionCreatedEvent(Guid Id, DateOnly Date, decimal Amount, int Type);
}
