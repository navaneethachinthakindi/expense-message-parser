using ExpenseMessageParser.Domain.Validation;

namespace ExpenseMessageParser.Domain;

/// <summary>
/// Wraps an outcome that can fail for expected business reasons (a rejected message),
/// so callers branch on <see cref="IsSuccess"/> instead of catching exceptions for control flow.
/// </summary>
public sealed class Result<T>
{
    private Result(bool isSuccess, T? value, ErrorCode errorCode, string? errorMessage)
    {
        IsSuccess = isSuccess;
        Value = value;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
    }

    public bool IsSuccess { get; }

    public T? Value { get; }

    public ErrorCode ErrorCode { get; }

    public string? ErrorMessage { get; }

    public static Result<T> Success(T value) => new(true, value, default, null);

    public static Result<T> Failure(ErrorCode errorCode, string errorMessage) =>
        new(false, default, errorCode, errorMessage);
}
