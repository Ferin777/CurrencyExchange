using CurrencyExchange.Data;
using CurrencyExchange.Data.Entities;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Requests;
using CurrencyExchange.Shared.Responses;
using CurrencyExchange.Shared.Security;
using Microsoft.EntityFrameworkCore;

namespace CurrencyExchange.Server.Services;

public sealed class UserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db) => _db = db;

    public async Task<GetRolesResponse> GetRolesAsync(CancellationToken ct)
    {
        var list = await _db.Roles
            .OrderBy(r => r.Id)
            .Select(r => new RoleDto(r.Id, r.Name, r.DisplayName))
            .ToListAsync(ct);
        return new GetRolesResponse(list);
    }

    public async Task<GetUsersResponse> GetUsersAsync(UserDto currentUser, CancellationToken ct)
    {
        AuthService.RequireAdmin(currentUser);

        var list = await _db.Users
            .Include(u => u.Role)
            .OrderBy(u => u.Login)
            .Select(u => new UserDto(
                u.Id, u.Login, u.FullName, u.RoleId,
                u.Role.Name, u.Role.DisplayName, u.IsActive, u.OperationLimitByn))
            .ToListAsync(ct);
        return new GetUsersResponse(list);
    }

    public async Task<UserDto> CreateAsync(
        CreateUserRequest request, UserDto currentUser, CancellationToken ct)
    {
        AuthService.RequireAdmin(currentUser);

        if (string.IsNullOrWhiteSpace(request.Login) || request.Login.Length < 3)
            throw new DomainException("VALIDATION", "Логин должен быть не короче 3 символов.");
        if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 6)
            throw new DomainException("VALIDATION", "Пароль должен быть не короче 6 символов.");
        if (string.IsNullOrWhiteSpace(request.FullName))
            throw new DomainException("VALIDATION", "ФИО обязательно.");
        if (await _db.Users.AnyAsync(u => u.Login == request.Login, ct))
            throw new DomainException("CONFLICT", "Пользователь с таким логином уже существует.");

        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Id == request.RoleId, ct)
            ?? throw new DomainException("NOT_FOUND", "Роль не найдена.");

        var (hash, salt) = PasswordHasher.Create(request.Password);
        var user = new User
        {
            Login = request.Login.Trim(),
            FullName = request.FullName.Trim(),
            PasswordHash = hash,
            PasswordSalt = salt,
            RoleId = request.RoleId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);

        return new UserDto(
            user.Id, user.Login, user.FullName, user.RoleId,
            role.Name, role.DisplayName, user.IsActive, user.OperationLimitByn);
    }

    public async Task<UserDto> SetActiveAsync(
        SetUserActiveRequest request, UserDto currentUser, CancellationToken ct)
    {
        AuthService.RequireAdmin(currentUser);

        if (request.UserId == currentUser.Id && !request.IsActive)
            throw new DomainException("VALIDATION", "Нельзя деактивировать самого себя.");

        var user = await _db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == request.UserId, ct)
            ?? throw new DomainException("NOT_FOUND", "Пользователь не найден.");

        user.IsActive = request.IsActive;
        await _db.SaveChangesAsync(ct);

        return new UserDto(
            user.Id, user.Login, user.FullName, user.RoleId,
            user.Role.Name, user.Role.DisplayName, user.IsActive, user.OperationLimitByn);
    }
}
