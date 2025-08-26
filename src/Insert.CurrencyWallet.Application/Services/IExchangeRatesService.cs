using Insert.CurrencyWallet.Application.Contracts;
using Insert.CurrencyWallet.Domain.Entities;

namespace Insert.CurrencyWallet.Application.Services;

public interface IExchangeRatesService
{
    Task UpdateExchangeRates(ExchangeRatesDto newExchangeRates, CancellationToken cancellationToken = default);
    ValueTask<ExchangeRates> GetRatesExchangeRates();
}