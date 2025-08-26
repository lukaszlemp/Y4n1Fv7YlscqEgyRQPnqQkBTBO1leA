using Insert.CurrencyWallet.Domain.Entities;

namespace Insert.CurrencyWallet.Domain.Repository;

public interface IExchangeRatesRepository
{
    Task<ExchangeRates?> GetExchangeRates(CancellationToken cancellationToken = default);

    void Update(ExchangeRates entity);

    Task Add(ExchangeRates entity, CancellationToken cancellationToken = default);
}