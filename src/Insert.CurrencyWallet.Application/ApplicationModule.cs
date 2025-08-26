using Autofac;
using Insert.CurrencyWallet.Application.Services;
using MediatR.Extensions.Autofac.DependencyInjection;
using MediatR.Extensions.Autofac.DependencyInjection.Builder;

namespace Insert.CurrencyWallet.Application;

public class ApplicationModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        var configuration = MediatRConfigurationBuilder
            .Create(ThisAssembly)
            .WithAllOpenGenericHandlerTypesRegistered()
            .Build();

        builder.RegisterMediatR(configuration);

        builder.RegisterType<ExchangeRatesService>()
            .As<IExchangeRatesService>()
            .SingleInstance();
    }
}