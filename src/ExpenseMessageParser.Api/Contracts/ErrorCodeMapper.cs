using ExpenseMessageParser.Domain.Validation;

namespace ExpenseMessageParser.Api.Contracts;

/// <summary>Maps the domain's <see cref="ErrorCode"/> to the wire-format code used in API error bodies.</summary>
internal static class ErrorCodeMapper
{
    public static string ToWireFormat(this ErrorCode errorCode) => errorCode switch
    {
        ErrorCode.UnclosedTag => "UNCLOSED_TAG",
        ErrorCode.MissingTotal => "MISSING_TOTAL",
        _ => errorCode.ToString().ToUpperInvariant()
    };
}
