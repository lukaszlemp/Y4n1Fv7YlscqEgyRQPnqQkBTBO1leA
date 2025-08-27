using Insert.CurrencyWallet.Application.Contracts;
using Insert.CurrencyWallet.Domain.Entities;

namespace Insert.CurrencyWallet.Application.Mapping;

internal static class ExchangeRatesMapper
{
    public static ExchangeRates ToEntity(this ExchangeRatesDto dto) 
        => new(dto.EffectiveDate, dto.Rates.ToDictionary(p => p.Code, p => p.Mid));

    public static ExchangeRatesDto ToDto(this ExchangeRates entity)
    {
        var ratesDto = entity.Rates.Select(p => new ExchangeRateItemDto(p.Key, p.Value));
        return new ExchangeRatesDto(entity.Date, ratesDto.ToList());
    }
}