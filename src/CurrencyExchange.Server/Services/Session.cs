using CurrencyExchange.Shared.DTOs;
using System.Security.Cryptography;

namespace CurrencyExchange.Server.Services;

public sealed class Session
{
    public string Token { get; }
    public UserDto User { get; }
    public DateTime ExpiresAt { get; }

    public Session(string token, UserDto user, DateTime expiresAt)
    {
        Token = token;
        User = user;
        ExpiresAt = expiresAt;
    }
}

public sealed class SessionManager
{
    private static readonly TimeSpan Ttl = TimeSpan.FromHours(8);
    private readonly Dictionary<string, Session> _map = new();
    private readonly object _lock = new();

    public Session Create(UserDto user)
    {
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .Replace("/", "_").Replace("+", "-").TrimEnd('=');
        var session = new Session(token, user, DateTime.UtcNow.Add(Ttl));
        lock (_lock) { _map[token] = session; }
        return session;
    }

    public Session? Get(string token)
    {
        lock (_lock)
        {
            if (!_map.TryGetValue(token, out var s)) return null;
            if (s.ExpiresAt <= DateTime.UtcNow) { _map.Remove(token); return null; }
            return s;
        }
    }

    public void Remove(string token)
    {
        lock (_lock) { _map.Remove(token); }
    }
}
