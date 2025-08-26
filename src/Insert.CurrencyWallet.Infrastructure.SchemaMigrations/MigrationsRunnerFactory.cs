using Insert.CurrencyWallet.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Insert.CurrencyWallet.Infrastructure.SchemaMigrations;

internal class MigrationsRunnerFactory : IDesignTimeDbContextFactory<CurrencyWalletDbContext>
{
    public CurrencyWalletDbContext CreateDbContext(string[] args)
    {
        if (args.Length != 1)
        {
            throw new InvalidOperationException("Invalid migration runner arguments");
        }

        return CreateDbContext(args[0]);
    }

    internal CurrencyWalletDbContext CreateDbContext(string connectionString)
    {
        var optionsBuilder = new DbContextOptionsBuilder<CurrencyWalletDbContext>()
            .UseSnakeCaseNamingConvention();
           
        optionsBuilder.UseNpgsql(connectionString, options =>
        {
            options.MigrationsAssembly(typeof(MigrationsRunnerFactory).Assembly.FullName);
            options.MigrationsHistoryTable(HistoryRepository.DefaultTableName); 
        });

        return new CurrencyWalletDbContext(optionsBuilder.Options);
        
    }
}