using CurrencyExchange.Data;
using CurrencyExchange.Data.Entities;
using CurrencyExchange.Shared.DTOs;
using CurrencyExchange.Shared.Protocol;
using CurrencyExchange.Shared.Requests;
using CurrencyExchange.Shared.Responses;
using Microsoft.EntityFrameworkCore;

namespace CurrencyExchange.Server.Services;

public sealed class RateService
{
    private readonly AppDbContext _db;
    private readonly RateUpdateService _updater;

    public RateService(AppDbContext db, RateUpdateService updater)
    {
        _db = db;
        _updater = updater;
    }

    public async Task<GetCurrenciesResponse> GetCurrenciesAsync(CancellationToken ct)
    {
        var list = await _db.Currencies
            .OrderBy(c => c.Code)
            .Select(c => new CurrencyDto(
                c.Id, c.Code, c.Name, c.Symbol, c.IsActive,
                c.RatePer, c.BuyMarginPercent, c.SellMarginPercent))
            .ToListAsync(ct);
        return new GetCurrenciesResponse(list);
    }

    public async Task<GetRatesResponse> GetRatesAsync(CancellationToken ct)
    {
        var list = await _db.ExchangeRates
            .Include(r => r.Currency)
            .Include(r => r.UpdatedByUser)
            .OrderBy(r => r.Currency.Code)
            .Select(r => new ExchangeRateDto(
                r.CurrencyId,
                r.Currency.Code,
                r.Currency.Name,
                r.Currency.RatePer,
                r.NbrbRate,
                r.NbrbRateDate,
                r.BuyRate,
                r.SellRate,
                r.UpdatedAt,
                r.UpdatedByUser != null ? r.UpdatedByUser.Login : null,
                r.UpdatedByUserId == null))
            .ToListAsync(ct);
        return new GetRatesResponse(list);
    }

    /// <summary>Публичные курсы — без токена, для калькулятора.</summary>
    public async Task<GetRatesResponse> GetPublicRatesAsync(CancellationToken ct)
    {
        var list = await _db.ExchangeRates
            .Include(r => r.Currency)
            .Where(r => r.Currency.IsActive && r.Currency.Code != "BYN")
            .OrderBy(r => r.Currency.Code)
            .Select(r => new ExchangeRateDto(
                r.CurrencyId,
                r.Currency.Code,
                r.Currency.Name,
                r.Currency.RatePer,
                r.NbrbRate,
                r.NbrbRateDate,
                r.BuyRate,
                r.SellRate,
                r.UpdatedAt,
                null,
                true))
            .ToListAsync(ct);
        return new GetRatesResponse(list);
    }

    public async Task<UpdateRateResponse> UpdateRateAsync(
        UpdateRateRequest request, UserDto user, CancellationToken ct)
    {
        AuthService.RequireAdmin(user);

        if (request.BuyRate <= 0 || request.SellRate <= 0)
            throw new DomainException("VALIDATION", "Курсы должны быть положительными.");
        if (request.BuyRate > request.SellRate)
            throw new DomainException("VALIDATION", "Курс покупки не должен превышать курс продажи.");

        var rate = await _db.ExchangeRates
            .Include(r => r.Currency)
            .FirstOrDefaultAsync(r => r.CurrencyId == request.CurrencyId, ct)
            ?? throw new DomainException("NOT_FOUND", "Валюта не найдена.");

        // Проверка коридора: отклонение от НБРБ не должно превышать 10% в любую сторону
        if (rate.NbrbRate > 0)
        {
            var deviationBuy  = Math.Abs(rate.BuyRate  - request.BuyRate)  / rate.NbrbRate * 100m;
            var deviationSell = Math.Abs(rate.SellRate - request.SellRate) / rate.NbrbRate * 100m;
            if (deviationBuy > 10m || deviationSell > 10m)
                throw new DomainException("VALIDATION",
                    "Отклонение от официального курса НБРБ не должно превышать 10%.");
        }

        rate.BuyRate = request.BuyRate;
        rate.SellRate = request.SellRate;
        rate.UpdatedAt = DateTime.UtcNow;
        rate.UpdatedByUserId = user.Id;
        await _db.SaveChangesAsync(ct);

        return new UpdateRateResponse(new ExchangeRateDto(
            rate.CurrencyId, rate.Currency.Code, rate.Currency.Name,
            rate.Currency.RatePer, rate.NbrbRate, rate.NbrbRateDate,
            rate.BuyRate, rate.SellRate, rate.UpdatedAt, user.Login, false));
    }

    public async Task<GetRatesResponse> RecalculateAsync(UserDto user, CancellationToken ct)
    {
        AuthService.RequireAdmin(user);
        await _updater.UpdateFromNbrbAsync(ct);
        return await GetRatesAsync(ct);
    }
}
