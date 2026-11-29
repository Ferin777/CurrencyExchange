namespace CurrencyExchange.Shared.DTOs;

public sealed record ClientDto(
    int Id,
    string FullName,
    string? Passport,
    string? Phone,
    string? Email,
    DateTime CreatedAt,
    bool IsActive);
