using Insert.CurrencyWallet.Application.Contracts;
using Insert.CurrencyWallet.Domain.Entities;

namespace Insert.CurrencyWallet.Application.Mapping;

internal static class WalletMapper
{
    public static WalletDto ToDto(this Wallet entity)
    {
        var balances = entity.Balances
            .Select(p => p.ToDto())
            .ToList();

        var wallet = new WalletDto(entity.Id, entity.Name, balances);
        return wallet;
    }

    private static WalletBalanceDto ToDto(this WalletBalance entity) => new(entity.CurrencyCode, entity.Amount);
}