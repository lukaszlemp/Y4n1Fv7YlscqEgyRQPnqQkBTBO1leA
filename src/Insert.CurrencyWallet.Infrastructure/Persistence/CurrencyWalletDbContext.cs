using Insert.CurrencyWallet.Application.Abstractions;
using Insert.CurrencyWallet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Insert.CurrencyWallet.Infrastructure.Persistence;

internal class CurrencyWalletDbContext : DbContext, IUnitOfWork
{
    public DbSet<ExchangeRates> ExchangeRates { get; private set; }
    public DbSet<Wallet> Wallets { get; private set; }
    public DbSet<WalletBalance> WalletBalances { get; private set; }

    public CurrencyWalletDbContext(DbContextOptions<CurrencyWalletDbContext> options)
     : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CurrencyWalletDbContext).Assembly);
    }
}