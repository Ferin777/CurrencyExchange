using CurrencyExchange.Shared.Enums;

namespace CurrencyExchange.Shared.DTOs;

public sealed record OperationDto(
    int Id,
    string OperationNumber,
    int? ClientId,
    string? ClientFullName,
    int CurrencyId,
    string CurrencyCode,
    OperationType Type,
    decimal Amount,
    decimal Rate,
    decimal AmountByn,
    int UserId,
    string UserLogin,
    DateTime CreatedAt,
    string? Comment,
    bool IsVoided,
    DateTime? VoidedAt,
    string? VoidedByLogin,
    string? VoidReason);
