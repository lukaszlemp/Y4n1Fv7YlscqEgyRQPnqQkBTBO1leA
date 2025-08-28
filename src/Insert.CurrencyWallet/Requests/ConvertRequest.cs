namespace Insert.CurrencyWallet.Requests;

/// <summary>
/// Request to convert funds between currencies in a wallet.
/// </summary>
/// <param name="CurrencyCodeFrom">The source currency code (e.g. "USD").</param>
/// <param name="CurrencyCodeTo">The target currency code (e.g. "EUR").</param>
/// <param name="Amount">The amount to convert.</param>
public record ConvertRequest(string CurrencyCodeFrom, string CurrencyCodeTo, decimal Amount);