using FluentAssertions;
using Insert.CurrencyWallet.Domain.Entities;

namespace Insert.CurrencyWallet.Domain.Tests;

public class WalletBalanceTests
{
    [Fact]
    public void Constructor_ShouldSetCurrencyAndAmount()
    {
        var balance = new WalletBalance("AED", 123.456m);

        balance.CurrencyCode.Should().Be("AED");
        balance.Amount.Should().Be(123.46m);
        balance.IsEmpty.Should().BeFalse();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Constructor_NegativeOrZeroAmount_ShouldThrow(decimal initialAmount)
    {
        Action act = () => new WalletBalance("AED", initialAmount);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Deposit_ShouldIncreaseAmount()
    {
        var balance = new WalletBalance("AFN", 100m);
        balance.Deposit(25.555m); 

        balance.Amount.Should().Be(125.56m);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Deposit_NegativeOrZero_ShouldThrow(decimal amount)
    {
        var balance = new WalletBalance("AFN", 100m);

        Action act = () => balance.Deposit(amount);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Withdraw_ShouldDecreaseAmount()
    {
        var balance = new WalletBalance("AFN", 100m);
        balance.Withdraw(40.555m); 

        balance.Amount.Should().Be(59.44m);
    }

    [Fact]
    public void Withdraw_MoreThanBalance_ShouldThrow()
    {
        var balance = new WalletBalance("AED", 50m);

        Action act = () => balance.Withdraw(60m);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void IsEmpty_ShouldReturnTrue_WhenAmountIsZero()
    {
        var balance = new WalletBalance("USD", 100m);
        balance.Withdraw(100m);

        balance.IsEmpty.Should().BeTrue();
    }

    [Fact]
    public void DepositAndWithdraw_ShouldUseCurrencyDecimals()
    {
        var balance = new WalletBalance("JPY", 100m);
        balance.Deposit(55.5m);
        balance.Amount.Should().Be(156m);

        balance.Withdraw(56.7m);
        balance.Amount.Should().Be(99m);
    }
}