using Insert.CurrencyWallet.Application.Queries.ListWallets;
using MediatR;

namespace Insert.CurrencyWallet.Application.Queries.GetWallet;

public record GetWalletQuery(int WalletId) : IRequest<GetWalletResponse>;