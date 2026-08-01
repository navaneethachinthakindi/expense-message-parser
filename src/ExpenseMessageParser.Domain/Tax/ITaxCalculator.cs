namespace ExpenseMessageParser.Domain.Tax;

public interface ITaxCalculator
{
    /// <param name="totalIncludingTax">The tax-inclusive total extracted from the message.</param>
    TaxBreakdown Calculate(decimal totalIncludingTax);
}

public sealed record TaxBreakdown(decimal SalesTax, decimal TotalExcludingTax);
