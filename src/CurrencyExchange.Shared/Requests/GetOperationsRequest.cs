using CurrencyExchange.Shared.Enums;

namespace CurrencyExchange.Shared.Requests;

public sealed record GetOperationsRequest(
    DateTime FromUtc,
    DateTime ToUtc,
    int? ClientId = null,
    int? CurrencyId = null,
    OperationType? Type = null,
    string? SearchText = null,
    bool IncludeVoided = true,
    int Limit = 1000);
