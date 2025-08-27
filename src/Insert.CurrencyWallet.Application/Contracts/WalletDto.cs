namespace Insert.CurrencyWallet.Application.Contracts;

public record WalletDto(int Id, string Name, List<WalletBalanceDto> Balances);