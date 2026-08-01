namespace ExpenseMessageParser.Domain;

public sealed record ParsedExpenseMessage(
    string CostCentre,
    decimal Total,
    decimal SalesTax,
    decimal TotalExcludingTax,
    string? PaymentMethod,
    IReadOnlyDictionary<string, string> AdditionalFields);
