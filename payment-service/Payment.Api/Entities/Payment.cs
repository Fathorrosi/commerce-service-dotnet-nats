namespace Payment.Api.Entities;

public class Payment
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public decimal Amount { get; set; }
    public string Method { get; set; } = string.Empty; // credit_card, bank_transfer, etc.
    public string Status { get; set; } = "pending"; // pending, paid, failed
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }
    public string? TransactionId { get; set; }
}
