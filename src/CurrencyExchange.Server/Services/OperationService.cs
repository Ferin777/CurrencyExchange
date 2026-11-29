using CurrencyExchange.Data;
using CurrencyExchange.Data.Entities;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Enums;
using CurrencyExchange.Shared.Requests;
using CurrencyExchange.Shared.Responses;
using Microsoft.EntityFrameworkCore;

namespace CurrencyExchange.Server.Services;

public sealed class OperationService
{
    private readonly AppDbContext _db;
    public OperationService(AppDbContext db) => _db = db;

    public async Task<CreateOperationResponse> CreateAsync(
        CreateOperationRequest request, UserDto user, CancellationToken ct)
    {
        if (request.Amount <= 0)
            throw new DomainException("VALIDATION", "Сумма должна быть положительной.");

        Client? client = null;
        if (request.ClientId.HasValue)
        {
            client = await _db.Clients.FirstOrDefaultAsync(c => c.Id == request.ClientId && c.IsActive, ct)
                ?? throw new DomainException("NOT_FOUND", "Клиент не найден или находится в архиве.");
        }

        var rate = await _db.ExchangeRates
            .Include(r => r.Currency)
            .FirstOrDefaultAsync(r => r.CurrencyId == request.CurrencyId, ct)
            ?? throw new DomainException("NOT_FOUND", "Курс для выбранной валюты не задан.");

        if (!rate.Currency.IsActive)
            throw new DomainException("VALIDATION", "Валюта неактивна.");

        var appliedRate = request.Type == OperationType.Buy ? rate.BuyRate : rate.SellRate;
        var amountByn = Math.Round(request.Amount * appliedRate, 2, MidpointRounding.AwayFromZero);

        if (user.OperationLimitByn.HasValue && amountByn > user.OperationLimitByn.Value)
            throw new DomainException("LIMIT_EXCEEDED", $"Превышен лимит операции. Ваш лимит: {user.OperationLimitByn.Value:N2} BYN, сумма операции: {amountByn:N2} BYN. Обратитесь к менеджеру.");

        var op = new Operation
        {
            ClientId = client?.Id,
            CurrencyId = rate.CurrencyId,
            Type = request.Type,
            Amount = request.Amount,
            Rate = appliedRate,
            AmountByn = amountByn,
            UserId = user.Id,
            CreatedAt = DateTime.UtcNow,
            Comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim()
        };
        _db.Operations.Add(op);
        await _db.SaveChangesAsync(ct);

        var created = await _db.Operations
            .Include(o => o.Client).Include(o => o.Currency)
            .Include(o => o.User).Include(o => o.VoidedByUser)
            .FirstAsync(o => o.Id == op.Id, ct);

        return new CreateOperationResponse(MapToDto(created));
    }

    public async Task<GetOperationsResponse> GetAsync(GetOperationsRequest request, CancellationToken ct)
    {
        var q = _db.Operations
            .Include(o => o.Client)
            .Include(o => o.Currency)
            .Include(o => o.User)
            .Include(o => o.VoidedByUser)
            .Where(o => o.CreatedAt >= request.FromUtc && o.CreatedAt <= request.ToUtc);

        if (request.ClientId.HasValue)     q = q.Where(o => o.ClientId == request.ClientId);
        if (request.CurrencyId.HasValue)   q = q.Where(o => o.CurrencyId == request.CurrencyId);
        if (request.Type.HasValue)         q = q.Where(o => o.Type == request.Type.Value);
        if (!request.IncludeVoided)        q = q.Where(o => !o.IsVoided);

        if (!string.IsNullOrWhiteSpace(request.SearchText))
        {
            var s = request.SearchText.Trim();
            q = q.Where(o =>
                (o.Client != null && o.Client.FullName.Contains(s)) ||
                (o.Comment != null && o.Comment.Contains(s)) ||
                o.User.Login.Contains(s));
        }

        var limit = Math.Clamp(request.Limit, 1, 5000);
        var list = await q.OrderByDescending(o => o.CreatedAt).Take(limit).ToListAsync(ct);
        return new GetOperationsResponse(list.Select(MapToDto).ToList());
    }

    public async Task<OperationDto> VoidAsync(VoidOperationRequest request, UserDto user, CancellationToken ct)
    {
        AuthService.RequireAdmin(user);

        if (string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Trim().Length < 5)
            throw new DomainException("VALIDATION", "Укажите причину аннулирования (не менее 5 символов).");

        var op = await _db.Operations
            .Include(o => o.Client).Include(o => o.Currency)
            .Include(o => o.User).Include(o => o.VoidedByUser)
            .FirstOrDefaultAsync(o => o.Id == request.OperationId, ct)
            ?? throw new DomainException("NOT_FOUND", "Операция не найдена.");

        if (op.IsVoided)
            throw new DomainException("VALIDATION", "Операция уже аннулирована.");

        op.IsVoided = true;
        op.VoidedAt = DateTime.UtcNow;
        op.VoidedByUserId = user.Id;
        op.VoidReason = request.Reason.Trim();
        await _db.SaveChangesAsync(ct);

        // Перечитать, чтобы в DTO попал VoidedByLogin
        var updated = await _db.Operations
            .Include(o => o.Client).Include(o => o.Currency)
            .Include(o => o.User).Include(o => o.VoidedByUser)
            .FirstAsync(o => o.Id == op.Id, ct);

        return MapToDto(updated);
    }

    private static OperationDto MapToDto(Operation o) =>
        new(o.Id,
            $"ВО-{o.CreatedAt.Year}-{o.Id:D6}",
            o.ClientId,
            o.Client?.FullName,
            o.CurrencyId,
            o.Currency.Code,
            o.Type,
            o.Amount,
            o.Rate,
            o.AmountByn,
            o.UserId,
            o.User.Login,
            o.CreatedAt,
            o.Comment,
            o.IsVoided,
            o.VoidedAt,
            o.VoidedByUser?.Login,
            o.VoidReason);
}
