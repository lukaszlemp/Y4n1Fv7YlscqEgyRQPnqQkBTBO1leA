namespace Insert.CurrencyWallet.Domain.Entities;

public class Wallet
{
    private readonly List<WalletBalance> _balances = [];

    private IDictionary<string, WalletBalance>? _balancesMap;
    
    private IDictionary<string, WalletBalance> BalancesMap => (_balancesMap ??= _balances.ToDictionary(c => c.CurrencyCode)); //for internal balances operations

    public int Id { get; private set; }

    public string Name { get; private set; } = default!; //this property will be set by EF

    public ICollection<WalletBalance> Balances => _balances.AsReadOnly(); //block direct operation on balances outside the aggregate root
    
    private Wallet()
    {
       
    }

    public Wallet(string name)
    {
        Name = name;
    }

    public void Deposit(string currencyCode, decimal amount)
    {
        var normalizedCode = NormalizeCode(currencyCode);
        if (BalancesMap.ContainsKey(normalizedCode) == false)
        {
            _balances.Add(new WalletBalance(normalizedCode, amount));
            ResetBalancesMap();
            return;
        }

        BalancesMap[normalizedCode].Deposit(amount);
    }

    public void Withdraw(string currencyCode, decimal amount)
    {
        var normalizedCode = NormalizeCode(currencyCode);
        if (BalancesMap.ContainsKey(normalizedCode) == false)
        {
            throw new DomainException($"Insufficient funds for currency {normalizedCode}");
        }

        BalancesMap[normalizedCode].Withdraw(amount);
        
        if(BalancesMap[normalizedCode].IsEmpty)
        {
            _balances.Remove(BalancesMap[normalizedCode]);
            ResetBalancesMap();
        }
    }

    public void Convert(string currencyCodeFrom, string currencyCodeTo, decimal amount, ExchangeRates rates)
    {
        var normalizedCodeFrom = NormalizeCode(currencyCodeFrom);
        var normalizedCodeTo = NormalizeCode(currencyCodeTo);

        if (BalancesMap.ContainsKey(normalizedCodeFrom) == false)
        {
            throw new DomainException($"Insufficient funds for currency {normalizedCodeFrom}");
        }
        
        var targetAmount = rates.Convert(normalizedCodeFrom, normalizedCodeTo, amount);

        Withdraw(normalizedCodeFrom, amount);
        Deposit(normalizedCodeTo, targetAmount);
    }

    private void ResetBalancesMap() => _balancesMap = null;

    public static string NormalizeCode(string currencyCode) => currencyCode.ToUpper();
}