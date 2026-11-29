using CurrencyExchange.Data;
using CurrencyExchange.Data.Entities;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Protocol;
using CurrencyExchange.Shared.Requests;
using CurrencyExchange.Shared.Responses;
using CurrencyExchange.Shared.Security;
using Microsoft.EntityFrameworkCore;

namespace CurrencyExchange.Server.Services;

public sealed class AuthService
{
    private readonly AppDbContext _db;
    private readonly SessionManager _sessions;

    public AuthService(AppDbContext db, SessionManager sessions)
    {
        _db = db;
        _sessions = sessions;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Login) || string.IsNullOrEmpty(request.Password))
            throw new DomainException("VALIDATION", "Логин и пароль обязательны.");

        var user = await _db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Login == request.Login, ct);

        if (user is null || !user.IsActive ||
            !PasswordHasher.Verify(request.Password, user.PasswordHash, user.PasswordSalt))
        {
            throw new DomainException("AUTH_INVALID", "Неверный логин или пароль.");
        }

        var dto = ToDto(user);
        var session = _sessions.Create(dto);
        var sessionDto = new SessionDto(session.Token, dto, session.ExpiresAt);
        return new LoginResponse(sessionDto);
    }

    public void Logout(string token) => _sessions.Remove(token);

    public static void RequireAdmin(UserDto user)
    {
        if (!string.Equals(user.RoleName, RoleNames.Administrator, StringComparison.Ordinal))
            throw new DomainException("FORBIDDEN", "Требуются права менеджера обменного пункта.");
    }

    private static UserDto ToDto(User u) =>
        new(u.Id, u.Login, u.FullName, u.RoleId, u.Role.Name, u.Role.DisplayName, u.IsActive, u.OperationLimitByn);
}
