using CurrencyExchange.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CurrencyExchange.Server.Services;

public sealed class RateUpdateService
{
    private readonly AppDbContext _db;
    private readonly NbrbRateService _nbrb;
    private readonly ILogger<RateUpdateService> _log;

    public RateUpdateService(AppDbContext db, NbrbRateService nbrb, ILogger<RateUpdateService> log)
    {
        _db = db;
        _nbrb = nbrb;
        _log = log;
    }

    public async Task UpdateFromNbrbAsync(CancellationToken ct)
    {
        var nbrbRates = await _nbrb.GetRatesAsync(ct);
        var byCode = nbrbRates
            .GroupBy(r => r.Cur_Abbreviation)
            .ToDictionary(g => g.Key, g => g.First());

        var currencies = await _db.Currencies
            .Include(c => c.Rate)
            .Where(c => c.Code != "BYN" && c.IsActive)
            .ToListAsync(ct);

        var updated = 0;
        foreach (var cur in currencies)
        {
            if (!byCode.TryGetValue(cur.Code, out var nbrb))
            {
                _log.LogWarning("NBRB rate not found for currency {Code}, skipping.", cur.Code);
                continue;
            }

            // НБРБ даёт Cur_OfficialRate за Cur_Scale единиц → приводим к 1 единице
            var perUnit = nbrb.Cur_OfficialRate / nbrb.Cur_Scale;

            var buyRate  = Math.Round(perUnit * (1 - cur.BuyMarginPercent  / 100m), 4);
            var sellRate = Math.Round(perUnit * (1 + cur.SellMarginPercent / 100m), 4);

            if (cur.Rate is null)
            {
                cur.Rate = new Data.Entities.ExchangeRate { CurrencyId = cur.Id };
                _db.ExchangeRates.Add(cur.Rate);
            }

            cur.Rate.NbrbRate      = Math.Round(perUnit, 6);
            cur.Rate.NbrbRateDate  = nbrb.Date;
            cur.Rate.BuyRate       = buyRate;
            cur.Rate.SellRate      = sellRate;
            cur.Rate.UpdatedAt     = DateTime.UtcNow;
            cur.Rate.UpdatedByUserId = null; // автоматическое обновление

            updated++;
            _log.LogInformation(
                "{Code}: NBRB {NbrbRate:F6} → Buy {BuyRate:F4} / Sell {SellRate:F4}",
                cur.Code, perUnit, buyRate, sellRate);
        }

        await _db.SaveChangesAsync(ct);
        _log.LogInformation("Auto-update complete. {Count} currencies updated.", updated);
    }
}
