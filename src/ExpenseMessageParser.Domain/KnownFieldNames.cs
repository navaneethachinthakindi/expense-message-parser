namespace ExpenseMessageParser.Domain;

/// <summary>
/// Tag names the domain assigns explicit meaning to. Any other tag encountered in a
/// message is still extracted, but surfaced generically rather than mapped to a typed property.
/// </summary>
public static class KnownFieldNames
{
    public const string CostCentre = "cost_centre";
    public const string Total = "total";
    public const string PaymentMethod = "payment_method";
}
