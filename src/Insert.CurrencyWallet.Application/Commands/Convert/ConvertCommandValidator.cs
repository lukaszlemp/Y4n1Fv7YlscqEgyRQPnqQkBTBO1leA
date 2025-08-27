using FluentValidation;
using Insert.CurrencyWallet.Application.Validation;

namespace Insert.CurrencyWallet.Application.Commands.Convert;

internal class ConvertCommandValidator : AbstractValidator<ConvertCommand>
{
    public ConvertCommandValidator()
    {
        this.RuleLevelCascadeMode = CascadeMode.Stop;
        this.ClassLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.WalletId)
            .GreaterThan(0);

        RuleFor(x => x.CurrencyCodeFrom)
            .NotEmpty();

        RuleFor(x => x.CurrencyCodeTo)
            .NotEmpty()
            
            .NotEqual(x => x.CurrencyCodeFrom)
            .WithMessage("Conversion must be between different currencies");
     
        RuleFor(x => x.Amount)
            .AmountRuleValidation(p => p.CurrencyCodeFrom);
    }
}