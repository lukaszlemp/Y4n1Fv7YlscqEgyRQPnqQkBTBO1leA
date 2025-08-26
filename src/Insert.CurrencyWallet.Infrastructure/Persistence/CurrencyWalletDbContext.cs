using Insert.CurrencyWallet.Application;
using Insert.CurrencyWallet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Insert.CurrencyWallet.Infrastructure.Persistence;

internal class CurrencyWalletDbContext : DbContext, IUnitOfWork
{
    public DbSet<ExchangeRates> ExchangeRates { get; private set; }

    public CurrencyWalletDbContext(DbContextOptions options)
     : base(options)
    {
       
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CurrencyWalletDbContext).Assembly);
    }
}