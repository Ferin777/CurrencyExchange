namespace CurrencyExchange.Data.Entities;

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;        // внутренний ключ
    public string DisplayName { get; set; } = string.Empty; // отображается в UI
    public string? Description { get; set; }
    public ICollection<User> Users { get; set; } = new List<User>();
}
