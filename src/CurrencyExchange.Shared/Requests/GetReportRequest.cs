namespace CurrencyExchange.Shared.Requests;

public sealed record GetReportRequest(
    DateTime FromUtc,
    DateTime ToUtc,
    int? CurrencyId = null);
