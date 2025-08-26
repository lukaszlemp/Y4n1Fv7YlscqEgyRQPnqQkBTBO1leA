using Autofac;
using Autofac.Extensions.DependencyInjection;
using Insert.CurrencyWallet.Application.Abstractions;
using Insert.CurrencyWallet.Infrastructure.ExternalServices;
using Insert.CurrencyWallet.Infrastructure.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Polly;

namespace Insert.CurrencyWallet.Infrastructure;

internal class ExchangeRatesModule : Module
{
    private readonly IConfiguration _configuration;

    public ExchangeRatesModule(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    protected override void Load(ContainerBuilder builder)
    {
        var sc = new ServiceCollection();

        sc.Configure<ExchangeRatesSettings>(_configuration.GetSection(ExchangeRatesSettings.SectionName));
        sc.AddHttpClient<INbpClient, NbpClient>((sp, client) =>
        {
            var settings = sp.GetRequiredService<IOptions<ExchangeRatesSettings>>().Value;
            client.BaseAddress = new Uri(settings.NbpApiAddress);
        }).AddTransientHttpErrorPolicy(cfg => cfg.WaitAndRetryAsync(3, _ => TimeSpan.FromSeconds(5)));

        sc.AddHostedService<ExchangeRatesScheduler>();

        builder.Populate(sc);
    }
}