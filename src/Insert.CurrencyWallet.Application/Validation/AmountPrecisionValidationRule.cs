using FluentValidation;
using Insert.CurrencyWallet.Domain;

namespace Insert.CurrencyWallet.Application.Validation;

internal static class AmountPrecisionValidationRule
{
    //validation for amount based on currency decimals
    public static IRuleBuilderOptions<T, decimal> AmountRuleValidation<T>(
        this IRuleBuilder<T, decimal> ruleBuilder,
        Func<T, string> currencyCodeFunc)
    {
        return ruleBuilder
            .GreaterThan(0)
            .Must((obj, amount) =>
            {
                var currencyCode = currencyCodeFunc(obj);
                var currencyDecimals = CurrencyIso4217Helper.GetCurrencyDecimals(currencyCode);

                var minCurrencyUnit = (decimal)Math.Pow(0.1, currencyDecimals);
                
                var scaleOk = amount == Math.Round(amount, currencyDecimals);

                if (currencyDecimals == 0)
                {
                    return amount > 0 && scaleOk;
                }

                return amount >= minCurrencyUnit && scaleOk;
            })
            .WithMessage(obj =>
            {
                var currencyCode = currencyCodeFunc(obj);
                var currencyDecimals = CurrencyIso4217Helper.GetCurrencyDecimals(currencyCode);

                return $"{currencyCode} must be provided as {currencyDecimals}-decimals value";
            });
    }
}