namespace Insert.CurrencyWallet.Requests;

public record WithdrawRequest(string CurrencyCode, decimal Amount);