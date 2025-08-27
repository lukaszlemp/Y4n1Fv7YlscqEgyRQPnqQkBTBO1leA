using System.Runtime.CompilerServices;

namespace Insert.CurrencyWallet.Domain.Entities;

public class Wallet
{
    private readonly List<WalletBalance> _balances = [];

    private IDictionary<string, WalletBalance>? _balancesMap;
    
    private IDictionary<string, WalletBalance> BalancesMap => (_balancesMap ??= _balances.ToDictionary(c => c.CurrencyCode)); //for internal balances operations

    public int Id { get; private set; }

    public string Name { get; private set; }

    public ICollection<WalletBalance> Balances => _balances.AsReadOnly(); //block direct operation on balances outside the aggregate root
    
    private Wallet()
    {
       
    }

    public void Deposit(string currencyCode, decimal amount)
    {
        if (BalancesMap.ContainsKey(currencyCode) == false)
        {
            _balances.Add(new WalletBalance(currencyCode, amount));
            ResetBalancesMap();
            return;
        }

        BalancesMap[currencyCode].Amount += amount;
    }

    public void Withdraw(string currencyCode, decimal amount)
    {
        if (BalancesMap.ContainsKey(currencyCode) == false)
        {
            throw new DomainException($"Insufficient funds for currency {currencyCode}");
        }

        BalancesMap[currencyCode].Withdraw(amount);
        
        if(BalancesMap[currencyCode].IsEmpty)
        {
            _balances.Remove(BalancesMap[currencyCode]);
            ResetBalancesMap();
        }
    }

    public void Convert(string fromCurrencyCode, string toCurrencyCode, decimal amount, ExchangeRates rates)
    {
        if (BalancesMap.ContainsKey(fromCurrencyCode) == false)
        {
            throw new DomainException($"Insufficient funds for currency {fromCurrencyCode}");
        }

        decimal plnValue = rates.ToPLN(fromCurrencyCode, amount);
        decimal targetAmount = rates.FromPLN(toCurrencyCode, plnValue);

        Withdraw(fromCurrencyCode, amount);
        Deposit(toCurrencyCode, targetAmount);
    }

    private void ResetBalancesMap() => _balancesMap = null;
}