using System.Globalization;
using ExpenseMessageParser.Domain;
using ExpenseMessageParser.Domain.Tax;
using ExpenseMessageParser.Domain.Tokenizing;
using ExpenseMessageParser.Domain.Validation;
using Microsoft.Extensions.Logging;

namespace ExpenseMessageParser.Application;

/// <summary>
/// Orchestrates the pipeline: tokenize -&gt; run validation rules -&gt; map known fields
/// (defaulting cost centre) -&gt; calculate tax -&gt; build the result. Depends only on
/// abstractions so each stage can be swapped or extended independently.
/// </summary>
public sealed class MessageParsingService : IMessageParsingService
{
    private readonly ITagTokenizer _tokenizer;
    private readonly IReadOnlyList<IValidationRule> _validationRules;
    private readonly ITaxCalculator _taxCalculator;
    private readonly ILogger<MessageParsingService> _logger;

    public MessageParsingService(
        ITagTokenizer tokenizer,
        IEnumerable<IValidationRule> validationRules,
        ITaxCalculator taxCalculator,
        ILogger<MessageParsingService> logger)
    {
        _tokenizer = tokenizer;
        _validationRules = validationRules.ToList();
        _taxCalculator = taxCalculator;
        _logger = logger;
    }

    public Result<ParsedExpenseMessage> Parse(string text)
    {
        // Log the input's length, never its content — the raw text may contain
        // personal or financial details from the source email.
        _logger.LogDebug("Parsing message of length {Length}", text?.Length ?? 0);

        var tokenizeResult = _tokenizer.Tokenize(text ?? string.Empty);
        if (!tokenizeResult.IsSuccess)
        {
            _logger.LogWarning(
                "Rejected message: {ErrorCode} - {ErrorMessage}",
                tokenizeResult.ErrorCode,
                tokenizeResult.ErrorMessage);
            return Result<ParsedExpenseMessage>.Failure(tokenizeResult.ErrorCode, tokenizeResult.ErrorMessage!);
        }

        var context = new ValidationContext(tokenizeResult.Value!);

        foreach (var rule in _validationRules)
        {
            var ruleResult = rule.Evaluate(context);
            if (!ruleResult.IsValid)
            {
                _logger.LogWarning(
                    "Rejected message: {ErrorCode} - {ErrorMessage}",
                    ruleResult.ErrorCode,
                    ruleResult.ErrorMessage);
                return Result<ParsedExpenseMessage>.Failure(ruleResult.ErrorCode!.Value, ruleResult.ErrorMessage!);
            }
        }

        // MissingTotalRule guarantees a non-blank <total> field is present at this point.
        var rawTotal = context.FieldsByName[KnownFieldNames.Total];
        if (!TryParseTotal(rawTotal, out var total))
        {
            var errorMessage = $"The <total> value '{rawTotal}' is not a valid non-negative number.";
            _logger.LogWarning("Rejected message: {ErrorCode} - {ErrorMessage}", ErrorCode.MissingTotal, errorMessage);
            return Result<ParsedExpenseMessage>.Failure(ErrorCode.MissingTotal, errorMessage);
        }

        var costCentre = context.TryGetField(KnownFieldNames.CostCentre, out var costCentreValue) &&
                          !string.IsNullOrWhiteSpace(costCentreValue)
            ? costCentreValue!
            : "UNKNOWN";

        context.TryGetField(KnownFieldNames.PaymentMethod, out var paymentMethod);

        var breakdown = _taxCalculator.Calculate(total);

        var additionalFields = context.FieldsByName
            .Where(kv => !IsKnownField(kv.Key) && !kv.Value.Contains('<'))
            .ToDictionary(kv => kv.Key, kv => kv.Value, StringComparer.OrdinalIgnoreCase);

        var parsed = new ParsedExpenseMessage(
            costCentre,
            total,
            breakdown.SalesTax,
            breakdown.TotalExcludingTax,
            string.IsNullOrWhiteSpace(paymentMethod) ? null : paymentMethod,
            additionalFields);

        _logger.LogInformation(
            "Parsed message successfully for cost centre {CostCentre}: total {Total}, sales tax {SalesTax}, total excluding tax {TotalExcludingTax}",
            costCentre,
            total,
            breakdown.SalesTax,
            breakdown.TotalExcludingTax);

        return Result<ParsedExpenseMessage>.Success(parsed);
    }

    private static bool TryParseTotal(string raw, out decimal total)
    {
        var cleaned = raw.Replace(",", string.Empty).Trim();
        return decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out total) && total >= 0;
    }

    private static bool IsKnownField(string name) =>
        string.Equals(name, KnownFieldNames.CostCentre, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(name, KnownFieldNames.Total, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(name, KnownFieldNames.PaymentMethod, StringComparison.OrdinalIgnoreCase);
}
