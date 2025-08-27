namespace Insert.CurrencyWallet.Domain;

public static class LoggingEvents
{
    public const int RetrieveExchangeRates = 100;

    public const int ExchangeRatesSchedulerStarted = 200;
    public const int ExchangeRatesSchedulerStopped = 201;
    public const int ExchangeRatesSchedulerError = 202;

    public const int WalletCreated = 300;
    public const int WalletsRetrieved = 301;
    public const int WalletBalanceChanged = 302;
}