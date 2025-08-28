using FluentValidation.TestHelper;
using Insert.CurrencyWallet.Application.Commands.Convert;

namespace Insert.CurrencyWallet.Application.Tests;

public class ConvertCommandValidatorTests
{
    private readonly ConvertCommandValidator _validator = new();

    [Fact]
    public void Should_Pass_For_Valid_Command()
    {
        var command = new ConvertCommand(
            WalletId: 1,
            CurrencyCodeFrom: "AFN",
            CurrencyCodeTo: "AED",
            Amount: 10
        );

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_WalletId_Is_Zero()
    {
        var command = new ConvertCommand(0, "AFN", "AED", 10);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.WalletId);
    }

    [Theory]
    [InlineData("", "AED")]
    [InlineData(null, "AED")]
    public void Should_Fail_When_CurrencyCodeFrom_Is_Invalid(string from, string to)
    {
        var command = new ConvertCommand(1, from, to, 10);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.CurrencyCodeFrom);
    }

    [Fact]
    public void Should_Fail_When_Currencies_Are_Equal()
    {
        var command = new ConvertCommand(1, "AFN", "AFN", 10m);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.CurrencyCodeTo)
            .WithErrorMessage("Conversion must be between different currencies");
    }

    [Theory]
    [InlineData(0)]       
    [InlineData(-5)]
    public void Should_Fail_When_Amount_Is_Invalid(decimal amount)
    {
        var command = new ConvertCommand(1, "AFN", "AED", amount);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Amount);
    }
}