using Insert.CurrencyWallet.Application.Contracts;

namespace Insert.CurrencyWallet.Application.Abstractions;

public interface INbpClient
{
    Task<ExchangeRatesDto> GetDailyMidExchangeRates(CancellationToken cancellationToken = default);
}