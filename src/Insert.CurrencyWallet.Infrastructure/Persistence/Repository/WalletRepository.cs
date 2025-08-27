using Insert.CurrencyWallet.Domain.Entities;
using Insert.CurrencyWallet.Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace Insert.CurrencyWallet.Infrastructure.Persistence.Repository;

internal class WalletRepository : IWalletRepository
{
    private readonly CurrencyWalletDbContext _dbContext;

    public WalletRepository(CurrencyWalletDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Wallet>> GetWallets(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Wallets
            .AsNoTracking()
            .Include(p => p.Balances)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> CheckWalletExists(string name, CancellationToken cancellationToken = default) 
        => _dbContext.Wallets
            .AnyAsync(p => p.Name == name, cancellationToken);

    public async Task<Wallet?> GetById(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Wallets
            .Include(p => p.Balances)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task Add(Wallet wallet, CancellationToken cancellationToken = default) 
        => await _dbContext.Wallets
            .AddAsync(wallet, cancellationToken);

    public void Update(Wallet wallet)
        => _dbContext.Wallets
            .Update(wallet);
}