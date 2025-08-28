namespace Insert.CurrencyWallet.Requests;

/// <summary>
/// Request to withdraw funds from a wallet.
/// </summary>
/// <param name="CurrencyCode">The currency code of the withdrawal (e.g. "USD").</param>
/// <param name="Amount">The amount to withdraw.</param>
public record WithdrawRequest(string CurrencyCode, decimal Amount);