using FluentAssertions;
using Insert.CurrencyWallet.Domain.Entities;

namespace Insert.CurrencyWallet.Domain.Tests;

public class WalletTests
{
    [Fact]
    public void Wallet_Creation_Should_SetName()
    {
        var wallet = new Wallet("MyWallet");

        wallet.Name.Should().Be("MyWallet");
        wallet.Balances.Should().BeEmpty();
    }

    [Fact]
    public void Deposit_NewCurrency_ShouldAddBalance()
    {
        var wallet = new Wallet("W");
        wallet.Deposit("AED", 100);

        wallet.Balances.Should().HaveCount(1);
        wallet.Balances.Should().ContainSingle(b => b.CurrencyCode == "AED" && b.Amount == 100);
    }

    [Fact]
    public void Deposit_ExistingCurrency_ShouldIncreaseAmount()
    {
        var wallet = new Wallet("W");
        wallet.Deposit("AED", 100);
        wallet.Deposit("aed", 50);

        wallet.Balances.Should().HaveCount(1);
        wallet.Balances.Should().ContainSingle(b => b.CurrencyCode == "AED" && b.Amount == 150);
    }

    [Fact]
    public void Withdraw_ShouldDecreaseAmount()
    {
        var wallet = new Wallet("W");
        wallet.Deposit("AFN", 100);

        wallet.Withdraw("AFN", 40);

        wallet.Balances.Should().ContainSingle(b => b.CurrencyCode == "AFN" && b.Amount == 60);
    }

    [Fact]
    public void Withdraw_ExactAmount_ShouldRemoveBalance()
    {
        var wallet = new Wallet("W");
        wallet.Deposit("AFN", 50);

        wallet.Withdraw("AFN", 50);

        wallet.Balances.Should().BeEmpty();
    }

    [Fact]
    public void Withdraw_InsufficientFunds_ShouldThrow()
    {
        var wallet = new Wallet("W");

        Action act = () => wallet.Withdraw("AED", 50);

        act.Should().Throw<DomainException>().WithMessage("*AED*");
    }

    [Fact]
    public void Convert_ShouldWithdrawFromSourceAndDepositToTarget()
    {
        var wallet = new Wallet("W");
        wallet.Deposit("AFN", 100);

        var exchangeRates = new FakeExchangeRates(new Dictionary<string, decimal>()
        {
            ["AFN"] = 0.5m,
            ["AED"] = 5
        });

        wallet.Convert("AFN", "AED", 50, exchangeRates);

        wallet.Balances.Should().ContainSingle(b => b.CurrencyCode == "AFN" && b.Amount == 50);
        wallet.Balances.Should().ContainSingle(b => b.CurrencyCode == "AED" && b.Amount == 5);
    }

    [Fact]
    public void Convert_InsufficientSource_ShouldThrow()
    {
        var wallet = new Wallet("W");
        var exchangeRates = new FakeExchangeRates(new Dictionary<string, decimal>());

        Action act = () => wallet.Convert("AFN", "AED", 50, exchangeRates);

        act.Should().Throw<DomainException>().WithMessage("*AFN*");
    }
}