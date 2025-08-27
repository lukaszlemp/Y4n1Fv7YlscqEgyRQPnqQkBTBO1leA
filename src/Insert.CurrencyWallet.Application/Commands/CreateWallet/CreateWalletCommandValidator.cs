using FluentValidation;

namespace Insert.CurrencyWallet.Application.Commands.CreateWallet;

internal class CreateWalletCommandValidator : AbstractValidator<CreateWalletCommand>
{
    public CreateWalletCommandValidator()
    {
        RuleFor(p => p.Name).NotEmpty();
    }
}