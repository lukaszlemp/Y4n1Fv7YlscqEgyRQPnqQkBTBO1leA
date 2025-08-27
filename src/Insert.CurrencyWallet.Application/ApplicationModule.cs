using Autofac;
using Autofac.Extensions.DependencyInjection;
using FluentValidation;
using Insert.CurrencyWallet.Application.Services;
using Insert.CurrencyWallet.Application.Validation;
using MediatR.Extensions.Autofac.DependencyInjection;
using MediatR.Extensions.Autofac.DependencyInjection.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Insert.CurrencyWallet.Application;

public class ApplicationModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        var mediatorPipeline = new[] { typeof(ValidationBehavior<,>) };

        var configuration = MediatRConfigurationBuilder
            .Create(ThisAssembly)
            .WithAllOpenGenericHandlerTypesRegistered()
            .WithCustomPipelineBehaviors(mediatorPipeline)
            .Build();

        builder.RegisterMediatR(configuration);

        builder.RegisterType<ExchangeRatesService>()
            .As<IExchangeRatesService>()
            .SingleInstance();

        var sc = new ServiceCollection();
        sc.AddValidatorsFromAssembly(ThisAssembly, includeInternalTypes: true);
        builder.Populate(sc);
    }
}