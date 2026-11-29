namespace CurrencyExchange.Shared.DTOs;

public sealed record UserDto(
    int Id,
    string Login,
    string FullName,
    int RoleId,
    string RoleName,
    string RoleDisplayName,
    bool IsActive,
    decimal? OperationLimitByn);
