namespace ExpenseMessageParser.Domain.Validation;

/// <summary>Rejects a message that has no &lt;total&gt; tag at all.</summary>
public sealed class MissingTotalRule : IValidationRule
{
    public ValidationRuleResult Evaluate(ValidationContext context)
    {
        if (!context.TryGetField(KnownFieldNames.Total, out var value) || string.IsNullOrWhiteSpace(value))
        {
            return ValidationRuleResult.Invalid(
                ErrorCode.MissingTotal,
                "The message does not contain a <total> field.");
        }

        return ValidationRuleResult.Valid;
    }
}
