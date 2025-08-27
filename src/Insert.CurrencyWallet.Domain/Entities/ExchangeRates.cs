namespace Insert.CurrencyWallet.Domain.Entities;

public class ExchangeRates
{
    private Dictionary<string, decimal> _rates = [];

    public int Id { get; private set; } 

    public DateTime Date { get; private set; }

    public IDictionary<string, decimal> Rates => _rates.AsReadOnly();

    private ExchangeRates() { }

    public ExchangeRates(DateTime date, Dictionary<string, decimal> rates)
    {
        Date = date.ToUniversalTime();
        this._rates = rates;
        InsertPlnRate();
    }
    
    public void UpdateRates(DateTime date, Dictionary<string, decimal> rates)
    {
        Date = date.ToUniversalTime();
        this._rates = rates;
        InsertPlnRate();
    }

    public decimal Convert(string fromCurrency, string toCurrency, decimal amount)
    {
        var pln = ToPln(fromCurrency, amount);
        return FromPln(toCurrency, pln);
    }

    private decimal ToPln(string currency, decimal amount)
        => amount * Rates[currency];

    private decimal FromPln(string currency, decimal plnAmount)
        => plnAmount / Rates[currency];

    private void InsertPlnRate()
    {
        const string plnCode = "PLN";

        if (Rates.ContainsKey(plnCode) == false)
        {
            _rates.Add(plnCode, 1);
        }
        
    } 
}