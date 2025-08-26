using MediatR;

namespace Insert.CurrencyWallet.Application.Commands.CreateNewWallet;

internal class CreateNewWalletHandler : IRequestHandler<CreateNewWalletCommand, CreateNewWalletResponse>
{
    public Task<CreateNewWalletResponse> Handle(CreateNewWalletCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateNewWalletResponse("ITS OK"));
    }
}