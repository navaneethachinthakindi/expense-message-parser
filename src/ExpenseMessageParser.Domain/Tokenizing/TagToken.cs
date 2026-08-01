namespace ExpenseMessageParser.Domain.Tokenizing;

/// <summary>A single matched open/close tag pair, with its inner text as the value.</summary>
public sealed record TagToken(string Name, string Value);
