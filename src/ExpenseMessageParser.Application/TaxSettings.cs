namespace ExpenseMessageParser.Application;

/// <summary>Bound from configuration (appsettings.json: "TaxSettings"). Defaults to NZ GST.</summary>
public sealed class TaxSettings
{
    public const string SectionName = "TaxSettings";

    public decimal Rate { get; set; } = 0.15m;
}
