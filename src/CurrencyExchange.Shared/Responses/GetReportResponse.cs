namespace CurrencyExchange.Shared.Responses;

public sealed record ReportCurrencyTotal(
    string CurrencyCode,
    decimal TotalAmount,
    decimal TotalAmountByn,
    int OperationCount);

public sealed record GetReportResponse(
    IReadOnlyList<ReportCurrencyTotal> Totals,
    int TotalOperationCount);
