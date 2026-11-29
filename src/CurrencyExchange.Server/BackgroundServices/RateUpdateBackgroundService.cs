using CurrencyExchange.Server.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CurrencyExchange.Server.BackgroundServices;

public sealed class RateUpdateBackgroundService : BackgroundService
{
    // НБРБ публикует официальные курсы раз в сутки (~13:00 Минск).
    // Проверяем раз в 6 часов — этого более чем достаточно и не спамит API НБРБ.
    private static readonly TimeSpan Interval = TimeSpan.FromHours(6);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RateUpdateBackgroundService> _log;

    public RateUpdateBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<RateUpdateBackgroundService> log)
    {
        _scopeFactory = scopeFactory;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        // Дать серверу стартовать (миграции, seed)
        try { await Task.Delay(TimeSpan.FromSeconds(5), ct); }
        catch (OperationCanceledException) { return; }

        while (!ct.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var updater = scope.ServiceProvider.GetRequiredService<RateUpdateService>();
                await updater.UpdateFromNbrbAsync(ct);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Automatic rate update failed. Will retry in {Hours} h.",
                    Interval.TotalHours);
            }

            try { await Task.Delay(Interval, ct); }
            catch (OperationCanceledException) { break; }
        }
    }
}
