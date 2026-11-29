using CurrencyExchange.Shared.Enums;

namespace CurrencyExchange.Data.Entities;

public class Operation
{
    public int Id { get; set; }

    public int? ClientId { get; set; }
    public Client? Client { get; set; }

    public int CurrencyId { get; set; }
    public Currency Currency { get; set; } = null!;

    public OperationType Type { get; set; }

    public decimal Amount { get; set; }
    public decimal Rate { get; set; }
    public decimal AmountByn { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? Comment { get; set; }

    // Аннулирование
    public bool IsVoided { get; set; }
    public DateTime? VoidedAt { get; set; }
    public int? VoidedByUserId { get; set; }
    public User? VoidedByUser { get; set; }
    public string? VoidReason { get; set; }
}
