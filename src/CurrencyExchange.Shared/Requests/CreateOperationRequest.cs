using CurrencyExchange.Shared.Enums;

namespace CurrencyExchange.Shared.Requests;

public sealed record CreateOperationRequest(
    int? ClientId,
    int CurrencyId,
    OperationType Type,
    decimal Amount,
    string? Comment);
