using Insert.CurrencyWallet.Domain.Entities;

namespace Insert.CurrencyWallet.Domain.Tests;

internal class FakeExchangeRates : ExchangeRates
{
    public FakeExchangeRates(Dictionary<string, decimal> rates)
        : base(new DateTime(2025, 08, 28), rates)
    {
        
    }
}