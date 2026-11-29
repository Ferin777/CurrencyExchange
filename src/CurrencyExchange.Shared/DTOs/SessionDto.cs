namespace CurrencyExchange.Shared.DTOs;

public sealed record SessionDto(string Token, UserDto User, DateTime ExpiresAt);
