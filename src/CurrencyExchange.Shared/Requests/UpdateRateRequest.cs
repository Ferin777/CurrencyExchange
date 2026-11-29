namespace CurrencyExchange.Shared.Requests;

public sealed record UpdateRateRequest(int CurrencyId, decimal BuyRate, decimal SellRate);
