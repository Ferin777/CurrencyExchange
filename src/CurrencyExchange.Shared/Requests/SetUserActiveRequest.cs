namespace CurrencyExchange.Shared.Requests;

public sealed record SetUserActiveRequest(int UserId, bool IsActive);
