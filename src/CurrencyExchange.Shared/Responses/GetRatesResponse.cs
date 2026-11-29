using CurrencyExchange.Shared.DTOs;

namespace CurrencyExchange.Shared.Responses;

public sealed record GetRatesResponse(IReadOnlyList<ExchangeRateDto> Rates);
