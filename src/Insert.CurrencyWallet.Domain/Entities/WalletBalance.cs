namespace Insert.CurrencyWallet.Domain.Entities;

public class WalletBalance
{
    public int Id { get; private set; }
    public int WalletId { get; private set; }
    public string CurrencyCode { get; private set; } = default!;
    public decimal Amount { get; private set; }

    public bool IsEmpty => Amount == 0;

    private WalletBalance()
    {
        
    }

    internal WalletBalance(string currencyCode, decimal initialAmount)
    {
        if (initialAmount <= 0)
        {
            throw new DomainException("Initial amount of wallet balance must be greater than 0");
        }

        CurrencyCode = currencyCode;
        Amount = Math.Round(initialAmount, CurrencyIso4217Helper.GetCurrencyDecimals(CurrencyCode));
    }

    public void Deposit(decimal amount)
    {
        var changeValue = Math.Round(amount, CurrencyIso4217Helper.GetCurrencyDecimals(CurrencyCode));

        if (changeValue <= 0)
        {
            throw new DomainException("Deposit amount must be greater than 0");
        }

        Amount += changeValue;
    }

    public void Withdraw(decimal amount)
    {
        var changeValue = Math.Round(amount, CurrencyIso4217Helper.GetCurrencyDecimals(CurrencyCode));

        if (changeValue <= 0)
        {
            throw new DomainException("Withdraw amount must be greater than 0");
        }

        if (Amount < changeValue)
        {
            throw new DomainException($"Insufficient funds for currency {CurrencyCode}");
        }

        Amount -= changeValue;
    }
}