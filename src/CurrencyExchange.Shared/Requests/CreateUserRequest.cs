namespace CurrencyExchange.Shared.Requests;

public sealed record CreateUserRequest(
    string Login,
    string Password,
    string FullName,
    int RoleId);
