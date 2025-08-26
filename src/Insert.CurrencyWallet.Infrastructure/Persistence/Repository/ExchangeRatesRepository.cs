using Insert.CurrencyWallet.Domain.Entities;
using Insert.CurrencyWallet.Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace Insert.CurrencyWallet.Infrastructure.Persistence.Repository;

internal class ExchangeRatesRepository : IExchangeRatesRepository
{
    private readonly CurrencyWalletDbContext _dbContext;

    public ExchangeRatesRepository(CurrencyWalletDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ExchangeRates?> GetExchangeRates(CancellationToken cancellationToken = default) 
        => _dbContext.ExchangeRates.AsNoTracking().FirstOrDefaultAsync(cancellationToken);

    public void Update(ExchangeRates entity)
        => _dbContext.ExchangeRates.Update(entity);

    public async Task Add(ExchangeRates entity, CancellationToken cancellationToken = default)
        => await _dbContext.ExchangeRates.AddAsync(entity, cancellationToken);
}