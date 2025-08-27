namespace Insert.CurrencyWallet.Domain.Entities;

public class WalletBalance
{
    public int Id { get; private set; }
    public int WalletId { get; internal set; }
    public string CurrencyCode { get; internal set; }
    public decimal Amount { get; internal set; }

    public bool IsEmpty => Amount == 0;

    private WalletBalance()
    {
        
    }

    internal WalletBalance(string currencyCode, decimal initialAmount)
    {
        if (initialAmount <= 0)
        {
            throw new DomainException("Initial amount of wallet balance must be greather than 0");
        }

        CurrencyCode = currencyCode;
    }

    public void Deposit(decimal amount) => Amount += amount;

    public void Withdraw(decimal amount)
    {
        if (Amount < amount)
        {
            throw new DomainException($"Insufficient funds for currency {CurrencyCode}");
        }

        Amount =- amount;
    }
}