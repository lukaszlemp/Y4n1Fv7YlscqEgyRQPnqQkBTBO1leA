using Autofac;
using Autofac.Extensions.DependencyInjection;
using Insert.CurrencyWallet.Application;
using Insert.CurrencyWallet.Infrastructure.Persistence;
using Insert.CurrencyWallet.Infrastructure.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Insert.CurrencyWallet.Infrastructure;

public class InfrastuctureModule : Module
{
    private readonly IConfiguration _configuration;

    public InfrastuctureModule(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterModule<ApplicationModule>();
        builder.RegisterModule<PersistenceModule>();
        builder.RegisterModule(new ExchangeRatesModule(_configuration));

        var sc = new ServiceCollection();
        sc.Configure<DbSettings>(_configuration.GetSection(DbSettings.SectionName));
      
        builder.Populate(sc);
        //TODO: Przenieśc Startup


    }
}