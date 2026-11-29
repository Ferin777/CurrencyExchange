using CurrencyExchange.Shared.DTOs;

namespace CurrencyExchange.Shared.Responses;

public sealed record GetOperationsResponse(IReadOnlyList<OperationDto> Operations);
