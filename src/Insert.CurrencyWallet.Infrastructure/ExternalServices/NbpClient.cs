using System.Net.Http.Json;
using Insert.CurrencyWallet.Application.Abstractions;
using Insert.CurrencyWallet.Application.Contracts;
using Insert.CurrencyWallet.Domain;
using Insert.CurrencyWallet.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Insert.CurrencyWallet.Infrastructure.ExternalServices;

internal class NbpClient : INbpClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger _logger;
    private readonly ExchangeRatesSettings _exchangeRatesSettings;

    public NbpClient(HttpClient httpClient, IOptions<ExchangeRatesSettings> exchangeRatesSettings, ILoggerFactory loggerFactory)
    {
        _httpClient = httpClient;
        _logger = loggerFactory.CreateLogger<NbpClient>();
        _exchangeRatesSettings = exchangeRatesSettings.Value ?? throw new ArgumentNullException(nameof(exchangeRatesSettings));
    }

    public async Task<ExchangeRatesDto> GetDailyMidExchangeRates(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(LoggingEvents.RetrieveExchangeRates, "Retrieving exchange rates from NBP.");

        var response = await _httpClient.GetAsync($"/api/exchangerates/tables/{_exchangeRatesSettings.Table}/", cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var exchangeRatesArray = await response.Content.ReadFromJsonAsync<ExchangeRatesDto[]>(cancellationToken);
        var exchangeRates = exchangeRatesArray?.FirstOrDefault();
        if (exchangeRates is null)
        {
            throw new InvalidOperationException("Invalid response from, NBP API");
        }

        _logger.LogInformation(LoggingEvents.RetrieveExchangeRates, $"Exchange rates ({exchangeRates.Rates.Count}) from {exchangeRates.EffectiveDate:O} retrieved from NBP.");

        return exchangeRates;
    }
}