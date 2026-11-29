using CurrencyExchange.Shared.DTOs;

namespace CurrencyExchange.Shared.Responses;

public sealed record GetUsersResponse(IReadOnlyList<UserDto> Users);
