using Autofac;
using Insert.CurrencyWallet.Application.Abstractions;
using Insert.CurrencyWallet.Application.Services;
using Insert.CurrencyWallet.Domain;
using Insert.CurrencyWallet.Infrastructure.Persistence;
using Insert.CurrencyWallet.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Insert.CurrencyWallet.Infrastructure;

public class ExchangeRatesScheduler : BackgroundService
{
    private readonly ILifetimeScope _lifetimeScope;
    private readonly ILogger _logger;
    private readonly ExchangeRatesSettings _exchangeRatesSettings;

    public ExchangeRatesScheduler(
        ILoggerFactory loggerFactory, 
        IOptions<ExchangeRatesSettings> exchangeRatesSettings, 
        ILifetimeScope lifetimeScope)
    {
        _lifetimeScope = lifetimeScope;
        _logger = loggerFactory.CreateLogger<ExchangeRatesScheduler>();
        _exchangeRatesSettings = exchangeRatesSettings.Value ?? throw new ArgumentNullException(nameof(exchangeRatesSettings));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(LoggingEvents.ExchangeRatesSchedulerStarted, "ExchangeRatesScheduler started.");

        while (stoppingToken.IsCancellationRequested == false)
        {
            var isFirstPopulationNeeded = await IsInitialPopulationNeeded(stoppingToken);
            if (isFirstPopulationNeeded == false)
            {
                var delay = GetNexRunTimespan();
                await Task.Delay(delay, stoppingToken);
            }

            try
            {
                await UpdateExchangeRates(stoppingToken);

                _logger.LogInformation($"Successfully called endpoint at {DateTime.Now}");
            }
            catch (Exception ex)
            {
                _logger.LogError(LoggingEvents.ExchangeRatesSchedulerError, ex, $"Exchange rate scheduler failed. Reason: {ex.Message}");
            }
        }

        _logger.LogInformation(LoggingEvents.ExchangeRatesSchedulerStopped, "ExchangeRatesScheduler stopped.");
    }

    private async Task UpdateExchangeRates(CancellationToken stoppingToken)
    {
        await using var childScope = _lifetimeScope.BeginLifetimeScope();

        var httpClient = childScope.Resolve<INbpClient>();
        var exchangeRates = await httpClient.GetDailyMidExchangeRates(stoppingToken);

        var exchangeRatesService = childScope.Resolve<IExchangeRatesService>();
        await exchangeRatesService.UpdateExchangeRates(exchangeRates, stoppingToken);
    }

    private async Task<bool> IsInitialPopulationNeeded(CancellationToken stoppingToken)
    {
        await using var childScope = _lifetimeScope.BeginLifetimeScope();
        var dbContext = childScope.Resolve<CurrencyWalletDbContext>();

        var exchangeRatesExists = await dbContext.ExchangeRates.AnyAsync(stoppingToken);
        if (exchangeRatesExists == false)
        {
            _logger.LogInformation(LoggingEvents.ExchangeRatesSchedulerStarted, "Populating initial exchange rates...");
        }

        return exchangeRatesExists == false;
    }

    private TimeSpan GetNexRunTimespan()
    {
        var now = DateTime.Now;
        var todayTarget = now.Date + _exchangeRatesSettings.SchedulerTime;

        var delay = todayTarget - now;
        if (delay < TimeSpan.Zero)
        {
            delay = todayTarget.AddDays(1) - now;
        }

        _logger.LogInformation(LoggingEvents.ExchangeRatesSchedulerStarted, $"Next run in {delay}");

        return delay;
    }
}