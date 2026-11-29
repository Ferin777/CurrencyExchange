using CurrencyExchange.Shared.DTOs;

namespace CurrencyExchange.Shared.Responses;

public sealed record UpdateRateResponse(ExchangeRateDto Rate);
