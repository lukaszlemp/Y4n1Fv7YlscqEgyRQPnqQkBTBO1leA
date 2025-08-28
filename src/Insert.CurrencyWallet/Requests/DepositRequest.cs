namespace Insert.CurrencyWallet.Requests;

/// <summary>
/// Request to deposit funds into a wallet.
/// </summary>
/// <param name="CurrencyCode">The currency code of the deposit (e.g. "USD").</param>
/// <param name="Amount">The amount to deposit.</param>
public record DepositRequest(string CurrencyCode, decimal Amount);