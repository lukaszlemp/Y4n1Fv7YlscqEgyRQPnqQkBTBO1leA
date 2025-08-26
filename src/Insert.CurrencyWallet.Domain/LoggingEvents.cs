namespace Insert.CurrencyWallet.Domain;

public static class LoggingEvents
{
    public const int RetrieveExchangeRates = 100;

    public const int ExchangeRatesSchedulerStarted = 200;
    public const int ExchangeRatesSchedulerStopped = 201;
    public const int ExchangeRatesSchedulerError = 202;
}