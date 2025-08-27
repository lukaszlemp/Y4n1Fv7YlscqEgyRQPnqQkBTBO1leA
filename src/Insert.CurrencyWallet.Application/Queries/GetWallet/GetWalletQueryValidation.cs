using FluentValidation;

namespace Insert.CurrencyWallet.Application.Queries.GetWallet;

internal class GetWalletQueryValidation : AbstractValidator<GetWalletQuery>
{
    public GetWalletQueryValidation()
    {
        RuleFor(p => p.WalletId).GreaterThan(0);
    }
}