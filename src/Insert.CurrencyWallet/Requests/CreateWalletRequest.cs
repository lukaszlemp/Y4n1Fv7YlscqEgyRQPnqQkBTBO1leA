namespace Insert.CurrencyWallet.Requests;

/// <summary>
/// Request to create a new wallet.
/// </summary>
/// <param name="Name">The name of the wallet.</param>
public record CreateWalletRequest(string Name);