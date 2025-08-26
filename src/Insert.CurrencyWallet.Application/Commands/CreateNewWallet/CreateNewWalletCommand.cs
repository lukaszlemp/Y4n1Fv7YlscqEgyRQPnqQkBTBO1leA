using MediatR;

namespace Insert.CurrencyWallet.Application.Commands.CreateNewWallet;

public record CreateNewWalletCommand(string Name) : IRequest<CreateNewWalletResponse>;