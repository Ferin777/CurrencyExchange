using CurrencyExchange.Data;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Requests;
using CurrencyExchange.Shared.Responses;
using Microsoft.EntityFrameworkCore;

namespace CurrencyExchange.Server.Services;

public sealed class ReportService
{
    private readonly AppDbContext _db;
    public ReportService(AppDbContext db) => _db = db;

    public async Task<GetReportResponse> GetAsync(GetReportRequest request, UserDto user, CancellationToken ct)
    {
        AuthService.RequireAdmin(user);

        if (request.FromUtc > request.ToUtc)
            throw new DomainException("VALIDATION", "Дата начала больше даты окончания.");

        var q = _db.Operations
            .Where(o => o.CreatedAt >= request.FromUtc && o.CreatedAt <= request.ToUtc && !o.IsVoided);

        if (request.CurrencyId.HasValue)
            q = q.Where(o => o.CurrencyId == request.CurrencyId.Value);

        var totals = await q
            .GroupBy(o => o.Currency.Code)
            .Select(g => new ReportCurrencyTotal(
                g.Key,
                g.Sum(o => o.Amount),
                g.Sum(o => o.AmountByn),
                g.Count()))
            .ToListAsync(ct);

        var total = await q.CountAsync(ct);
        return new GetReportResponse(totals, total);
    }
}
