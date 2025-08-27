using MediatR;

namespace Insert.CurrencyWallet.Application.Queries.ListWallets;

public record ListWalletsQuery : IRequest<ListWalletsResponse>;