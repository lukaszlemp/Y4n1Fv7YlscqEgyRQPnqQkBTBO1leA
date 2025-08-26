using Insert.CurrencyWallet.Application.Contracts;
using Insert.CurrencyWallet.Domain.Entities;
using Insert.CurrencyWallet.Domain.ValueObjects;

namespace Insert.CurrencyWallet.Application.Mapping;

internal static class ExchangeRatesMapper
{
    public static ExchangeRates ToEntity(this ExchangeRatesDto dto)
    {
        var exchangeRatesVo = dto.Rates.Select(p => new ExchangeRateItemVo()
        {
            Code = p.Code,
            Currency = p.Currency,
            Rate = p.Mid
        });

        return new ExchangeRates(dto.EffectiveDate, exchangeRatesVo);
    }

    public static ExchangeRatesDto ToDto(this ExchangeRates entity)
    {
        var ratesDto = entity.Rates.Select(p => new ExchangeRateItemDto(p.Code, p.Currency, p.Rate));
        return new ExchangeRatesDto(entity.Date, ratesDto.ToList());
    }
}