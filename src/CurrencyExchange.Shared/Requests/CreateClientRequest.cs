namespace CurrencyExchange.Shared.Requests;

public sealed record CreateClientRequest(
    string FullName,
    string? Passport,
    string? Phone,
    string? Email);
