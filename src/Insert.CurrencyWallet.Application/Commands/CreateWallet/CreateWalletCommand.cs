using MediatR;

namespace Insert.CurrencyWallet.Application.Commands.CreateWallet;

public record CreateWalletCommand(string Name) : IRequest<CreateWalletResponse>;