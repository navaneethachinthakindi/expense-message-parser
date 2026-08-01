namespace ExpenseMessageParser.Domain.Validation;

/// <summary>
/// One independent failure-condition check. New rules are added by implementing this
/// interface and registering the implementation — the pipeline that runs them never changes.
/// </summary>
public interface IValidationRule
{
    ValidationRuleResult Evaluate(ValidationContext context);
}

public sealed record ValidationRuleResult(bool IsValid, ErrorCode? ErrorCode = null, string? ErrorMessage = null)
{
    public static ValidationRuleResult Valid { get; } = new(true);

    public static ValidationRuleResult Invalid(ErrorCode errorCode, string errorMessage) =>
        new(false, errorCode, errorMessage);
}
