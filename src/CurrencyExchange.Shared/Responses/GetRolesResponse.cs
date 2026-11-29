using CurrencyExchange.Shared.DTOs;

namespace CurrencyExchange.Shared.Responses;

public sealed record GetRolesResponse(IReadOnlyList<RoleDto> Roles);
