namespace ExpenseMessageParser.Domain.Tax;

/// <summary>Splits a tax-inclusive total into tax and ex-tax amounts at a fixed percentage rate.</summary>
public sealed class PercentageTaxCalculator : ITaxCalculator
{
    private readonly decimal _rate;

    public PercentageTaxCalculator(decimal rate)
    {
        if (rate < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rate), "Tax rate cannot be negative.");
        }

        _rate = rate;
    }

    public TaxBreakdown Calculate(decimal totalIncludingTax)
    {
        var totalExcludingTax = totalIncludingTax / (1 + _rate);
        var salesTax = totalIncludingTax - totalExcludingTax;

        return new TaxBreakdown(
            Math.Round(salesTax, 2, MidpointRounding.AwayFromZero),
            Math.Round(totalExcludingTax, 2, MidpointRounding.AwayFromZero));
    }
}
