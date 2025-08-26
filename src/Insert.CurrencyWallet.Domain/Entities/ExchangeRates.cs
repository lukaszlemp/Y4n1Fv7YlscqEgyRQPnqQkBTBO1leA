using Insert.CurrencyWallet.Domain.ValueObjects;

namespace Insert.CurrencyWallet.Domain.Entities;

public class ExchangeRates
{
    private Dictionary<string, decimal>? _ratesToPln;

    public int Id { get; private set; } 

    public DateTime Date { get; private set; }

    public List<ExchangeRateItemVo> Rates { get; private set; } = new();

    private Dictionary<string, decimal> RatesToPln => (_ratesToPln ??= Rates.ToDictionary(r => r.Code, r => r.Rate));

    private ExchangeRates() { }

    public ExchangeRates(DateTime date, IEnumerable<ExchangeRateItemVo> rates)
    {
        Date = date.ToUniversalTime();
        Rates = rates.ToList();
    }
    
    public void UpdateRates(DateTime date, IEnumerable<ExchangeRateItemVo> rates)
    {
        Date = date.ToUniversalTime();
        Rates = rates.ToList();
    }

    public decimal ToPLN(string currency, decimal amount) //TODO: walidacja czy slownik zawiera
        => amount * RatesToPln[currency];

    public decimal FromPLN(string currency, decimal plnAmount)
        => plnAmount / RatesToPln[currency];

    public decimal Convert(string fromCurrency, string toCurrency, decimal amount)
    {
        var pln = ToPLN(fromCurrency, amount);
        return FromPLN(toCurrency, pln);
    }

}