using System.Reflection;
using Autofac;
using Autofac.Builder;
using Autofac.Core;
using Microsoft.Extensions.Logging;

namespace Insert.CurrencyWallet.Shared;

public static class ContainerBuilderExtensions
{
    public static IRegistrationBuilder<TLimit, TReflectionActivatorData, TStyle> WithLoggerParameter<TLimit, TReflectionActivatorData, TStyle>(
        this IRegistrationBuilder<TLimit, TReflectionActivatorData, TStyle> registration) where TReflectionActivatorData : ReflectionActivatorData
    {
        var loggerParameter = new ResolvedParameter((param, ctx) => typeof(ILogger).GetTypeInfo().IsAssignableFrom(param.ParameterType),
            (param, ctx) => ctx.Resolve<ILoggerFactory>().CreateLogger(param.Member.DeclaringType!.Name));
        return registration.WithParameter(loggerParameter);
    }
}