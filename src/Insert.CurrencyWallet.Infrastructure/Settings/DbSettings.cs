namespace Insert.CurrencyWallet.Infrastructure.Settings;

public record DbSettings
{
    public const string SectionName = nameof(DbSettings);

    public required string ConnectionString { get; init; }
}