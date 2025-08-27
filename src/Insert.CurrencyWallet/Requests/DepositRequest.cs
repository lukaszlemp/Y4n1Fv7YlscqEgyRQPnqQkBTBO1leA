namespace Insert.CurrencyWallet.Requests;

public record DepositRequest(string CurrencyCode, decimal Amount);