using Insert.CurrencyWallet.Application.Contracts;

namespace Insert.CurrencyWallet.Application.Queries.ListWallets;

public record ListWalletsResponse(List<WalletDto> Wallets);