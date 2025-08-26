namespace Insert.CurrencyWallet.Application.Contracts;

public record ExchangeRatesDto(DateTime EffectiveDate, List<ExchangeRateItemDto> Rates);