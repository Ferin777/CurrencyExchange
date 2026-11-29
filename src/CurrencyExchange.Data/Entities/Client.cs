namespace CurrencyExchange.Data.Entities;

public class Client
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Passport { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public ICollection<Operation> Operations { get; set; } = new List<Operation>();
}
