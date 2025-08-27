namespace Insert.CurrencyWallet.Requests;

public record ConvertRequest(string CurrencyCodeFrom, string CurrencyCodeTo, decimal Amount);