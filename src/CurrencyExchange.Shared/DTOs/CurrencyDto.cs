namespace CurrencyExchange.Shared.DTOs;

public sealed record CurrencyDto(
    int Id,
    string Code,
    string Name,
    string? Symbol,
    bool IsActive,
    int RatePer,
    decimal BuyMarginPercent,
    decimal SellMarginPercent);
