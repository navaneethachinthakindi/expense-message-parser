namespace ExpenseMessageParser.Api.Contracts;

public sealed record ParsedMessageResponse(
    string CostCentre,
    decimal Total,
    decimal SalesTax,
    decimal TotalExcludingTax,
    string? PaymentMethod,
    IReadOnlyDictionary<string, string> AdditionalFields);
