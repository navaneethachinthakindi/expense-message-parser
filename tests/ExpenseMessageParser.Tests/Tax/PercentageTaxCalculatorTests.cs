using ExpenseMessageParser.Domain.Tax;
using FluentAssertions;
using Xunit;

namespace ExpenseMessageParser.Tests.Tax;

public class PercentageTaxCalculatorTests
{
    [Fact]
    public void Calculate_InclusiveTotalAtFifteenPercent_ReturnsCorrectBreakdown()
    {
        var sut = new PercentageTaxCalculator(0.15m);

        var result = sut.Calculate(35000m);

        result.TotalExcludingTax.Should().Be(30434.78m);
        result.SalesTax.Should().Be(4565.22m);
    }

    [Fact]
    public void Calculate_ZeroTotal_ReturnsZeroBreakdown()
    {
        var sut = new PercentageTaxCalculator(0.15m);

        var result = sut.Calculate(0m);

        result.TotalExcludingTax.Should().Be(0m);
        result.SalesTax.Should().Be(0m);
    }

    [Fact]
    public void Calculate_ZeroRate_ReturnsWholeAmountAsExcludingTax()
    {
        var sut = new PercentageTaxCalculator(0m);

        var result = sut.Calculate(100m);

        result.TotalExcludingTax.Should().Be(100m);
        result.SalesTax.Should().Be(0m);
    }

    [Fact]
    public void Constructor_NegativeRate_ThrowsArgumentOutOfRangeException()
    {
        var act = () => new PercentageTaxCalculator(-0.1m);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
