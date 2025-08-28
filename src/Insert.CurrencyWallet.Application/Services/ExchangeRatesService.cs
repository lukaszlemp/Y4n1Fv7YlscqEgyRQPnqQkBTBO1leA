using Autofac;
using Insert.CurrencyWallet.Application.Abstractions;
using Insert.CurrencyWallet.Application.Contracts;
using Insert.CurrencyWallet.Application.Mapping;
using Insert.CurrencyWallet.Domain.Entities;
using Insert.CurrencyWallet.Domain.Repository;

namespace Insert.CurrencyWallet.Application.Services;

internal class ExchangeRatesService : IExchangeRatesService
{
    private readonly ILifetimeScope _lifetimeScope;

    private ExchangeRatesDto? _cachedExchangeRates;

    public ExchangeRatesService(ILifetimeScope lifetimeScope)
    {
        _lifetimeScope = lifetimeScope;
    }

    public async Task UpdateExchangeRates(ExchangeRatesDto newExchangeRates, CancellationToken cancellationToken = default)
    {
        await using var childScope = _lifetimeScope.BeginLifetimeScope();
        var exchangeRatesRepository = childScope.Resolve<IExchangeRatesRepository>();
        var uow = childScope.Resolve<IUnitOfWork>();
        
        var currentExchangeRates = await exchangeRatesRepository.GetExchangeRates(cancellationToken);
        if (currentExchangeRates is null)
        {
            var newEntityObj = newExchangeRates.ToEntity();
            currentExchangeRates = newEntityObj;
            await exchangeRatesRepository.Add(currentExchangeRates, cancellationToken);
        }
        else if (currentExchangeRates.Date != newExchangeRates.EffectiveDate) //Do update only when there are new exchange rates
        {
            currentExchangeRates.UpdateRates(newExchangeRates.EffectiveDate, newExchangeRates.Rates.ToDictionary(p => p.Code, p => p.Mid));
            exchangeRatesRepository.Update(currentExchangeRates);
        }

        _cachedExchangeRates = newExchangeRates;

        await uow.SaveChangesAsync(cancellationToken);
    }

    public async ValueTask<ExchangeRates> GetExchangeRates()
    {
        if (_cachedExchangeRates is not null)
        {
            return _cachedExchangeRates.ToEntity();
        }

        await using var childScope = _lifetimeScope.BeginLifetimeScope();
        var repository = childScope.Resolve<IExchangeRatesRepository>();

        var entity = await repository.GetExchangeRates();

        if (entity is null)
        {
            throw new InvalidOperationException("Exchange rates were not received yet");
        }

        _cachedExchangeRates = entity.ToDto();

        return entity;
    }

    public async ValueTask<bool> ContainsExchangeRate(string currencyCode)
    {
        var exchangeRates = await GetExchangeRates();
        return exchangeRates.Rates.ContainsKey(Wallet.NormalizeCode(currencyCode));
    }
}