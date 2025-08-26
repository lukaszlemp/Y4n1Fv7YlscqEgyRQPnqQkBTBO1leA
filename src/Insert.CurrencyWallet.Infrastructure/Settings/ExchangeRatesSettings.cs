namespace Insert.CurrencyWallet.Infrastructure.Settings;

public record ExchangeRatesSettings
{
    public const string SectionName = nameof(ExchangeRatesSettings);

    public required string NbpApiAddress { get; init; }
    public required string Table {get; init; }
    public required TimeSpan SchedulerTime { get; init; }
}