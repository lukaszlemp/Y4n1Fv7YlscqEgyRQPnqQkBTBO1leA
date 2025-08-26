namespace Insert.CurrencyWallet.Domain.ValueObjects;

public class ExchangeRateItemVo
{
    public required string Code { get; init; }
    public required string Currency { get; init; }
    public required decimal Rate { get; init; }
}