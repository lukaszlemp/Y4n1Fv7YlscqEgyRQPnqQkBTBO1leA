using FluentValidation;
using Insert.CurrencyWallet.Application.Validation;

namespace Insert.CurrencyWallet.Application.Commands.Deposit;

internal class DepositCommandValidator : AbstractValidator<DepositCommand>
{
    public DepositCommandValidator()
    {
        this.RuleLevelCascadeMode = CascadeMode.Stop;
        this.ClassLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.WalletId)
            .GreaterThan(0);

        RuleFor(x => x.CurrencyCode)
            .NotEmpty();

        RuleFor(x => x.Amount)
            .AmountRuleValidation(p => p.CurrencyCode);
    }
}