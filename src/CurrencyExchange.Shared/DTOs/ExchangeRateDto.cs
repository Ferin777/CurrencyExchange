namespace CurrencyExchange.Shared.DTOs;

public sealed record ExchangeRateDto(
    int CurrencyId,
    string CurrencyCode,
    string CurrencyName,
    int RatePer,
    decimal NbrbRate,
    DateTime? NbrbRateDate,
    decimal BuyRate,
    decimal SellRate,
    DateTime UpdatedAt,
    string? UpdatedByLogin,
    bool IsAutoUpdated);
