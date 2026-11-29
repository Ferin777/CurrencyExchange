using CurrencyExchange.Data;
using CurrencyExchange.Data.Entities;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Requests;
using CurrencyExchange.Shared.Responses;
using Microsoft.EntityFrameworkCore;

namespace CurrencyExchange.Server.Services;

public sealed class ClientService
{
    private readonly AppDbContext _db;
    public ClientService(AppDbContext db) => _db = db;

    public async Task<GetClientsResponse> GetAsync(GetClientsRequest request, CancellationToken ct)
    {
        var q = _db.Clients.AsQueryable();
        if (!request.IncludeArchived)
            q = q.Where(c => c.IsActive);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.Trim();
            q = q.Where(c =>
                c.FullName.Contains(s) ||
                (c.Passport != null && c.Passport.Contains(s)) ||
                (c.Phone != null && c.Phone.Contains(s)));
        }

        var limit = Math.Clamp(request.Limit, 1, 2000);
        var list = await q.OrderByDescending(c => c.IsActive).ThenBy(c => c.FullName).Take(limit)
            .Select(c => new ClientDto(c.Id, c.FullName, c.Passport, c.Phone, c.Email, c.CreatedAt, c.IsActive))
            .ToListAsync(ct);
        return new GetClientsResponse(list);
    }

    public async Task<CreateClientResponse> CreateAsync(CreateClientRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
            throw new DomainException("VALIDATION", "ФИО обязательно.");

        var client = new Client
        {
            FullName = request.FullName.Trim(),
            Passport = string.IsNullOrWhiteSpace(request.Passport) ? null : request.Passport.Trim(),
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };
        _db.Clients.Add(client);
        await _db.SaveChangesAsync(ct);

        return new CreateClientResponse(new ClientDto(
            client.Id, client.FullName, client.Passport, client.Phone, client.Email, client.CreatedAt, client.IsActive));
    }

    public async Task DeleteAsync(DeleteClientRequest request, CancellationToken ct)
    {
        var client = await _db.Clients.FirstOrDefaultAsync(c => c.Id == request.ClientId, ct)
            ?? throw new DomainException("NOT_FOUND", "Клиент не найден.");

        if (!client.IsActive)
            throw new DomainException("VALIDATION", "Клиент уже находится в архиве.");

        // Мягкое удаление — операции сохраняют ссылку на клиента
        client.IsActive = false;
        await _db.SaveChangesAsync(ct);
    }
}
