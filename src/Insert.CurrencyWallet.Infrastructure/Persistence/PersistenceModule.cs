using Autofac;
using Insert.CurrencyWallet.Application.Abstractions;
using Insert.CurrencyWallet.Domain.Repository;
using Insert.CurrencyWallet.Infrastructure.Persistence.Repository;
using Insert.CurrencyWallet.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Insert.CurrencyWallet.Infrastructure.Persistence;

internal class PersistenceModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.Register(ctx =>
            {
                var dbSettings = ctx.Resolve<IOptions<DbSettings>>().Value;

                var dataSourceBuilder = new NpgsqlDataSourceBuilder(dbSettings.ConnectionString)
                    .EnableDynamicJson();

                return dataSourceBuilder.Build();
            })
            .AsSelf()
            .SingleInstance();

        builder.Register(ctx =>
            {
                var loggerFactory = ctx.Resolve<ILoggerFactory>();
                
                var dataSource = ctx.Resolve<NpgsqlDataSource>();
                var optionsBuilder = new DbContextOptionsBuilder<CurrencyWalletDbContext>()
                    .UseNpgsql(dataSource,
                        x => x.MigrationsHistoryTable(HistoryRepository.DefaultTableName)
                            .CommandTimeout(300))
                    .UseSnakeCaseNamingConvention()
                    .UseLoggerFactory(loggerFactory);

                var env = ctx.Resolve<IHostEnvironment>();
                if (env.IsProduction() == false)
                {
                    optionsBuilder = optionsBuilder
                        .EnableSensitiveDataLogging()
                        .EnableDetailedErrors();
                }

                return optionsBuilder.Options;
            })
            .AsSelf()
            .InstancePerLifetimeScope();

        builder.RegisterType<CurrencyWalletDbContext>()
            .AsSelf()
            .As<IUnitOfWork>()
            .InstancePerLifetimeScope();

        builder.RegisterType<ExchangeRatesRepository>()
            .As<IExchangeRatesRepository>()
            .InstancePerLifetimeScope();

        builder.RegisterType<WalletRepository>()
            .As<IWalletRepository>()
            .InstancePerLifetimeScope();
    }
}