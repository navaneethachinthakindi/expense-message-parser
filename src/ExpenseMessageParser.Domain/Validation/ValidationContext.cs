using ExpenseMessageParser.Domain.Tokenizing;

namespace ExpenseMessageParser.Domain.Validation;

/// <summary>Read-only view over the tokens produced by the tokenizer, shared by every validation rule.</summary>
public sealed class ValidationContext
{
    public ValidationContext(IReadOnlyList<TagToken> tokens)
    {
        Tokens = tokens;
        FieldsByName = tokens
            .GroupBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Value, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<TagToken> Tokens { get; }

    public IReadOnlyDictionary<string, string> FieldsByName { get; }

    public bool TryGetField(string name, out string? value) => FieldsByName.TryGetValue(name, out value);
}
