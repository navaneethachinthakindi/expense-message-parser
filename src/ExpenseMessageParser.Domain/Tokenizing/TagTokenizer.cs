using ExpenseMessageParser.Domain.Validation;

namespace ExpenseMessageParser.Domain.Tokenizing;

/// <summary>
/// Stack-based scanner rather than regex or an XML parser: the input is free text with
/// embedded tag "islands", not a single well-formed document, and a stack is what lets
/// nested tags (e.g. &lt;cost_centre&gt; inside &lt;expense&gt;) each yield their own token
/// while still detecting an unclosed or mismatched tag anywhere in the message.
/// </summary>
public sealed class TagTokenizer : ITagTokenizer
{
    public Result<IReadOnlyList<TagToken>> Tokenize(string text)
    {
        var tokens = new List<TagToken>();
        var stack = new Stack<(string Name, int ValueStart)>();

        var i = 0;
        while (i < text.Length)
        {
            if (text[i] != '<')
            {
                i++;
                continue;
            }

            var closeBracket = text.IndexOf('>', i + 1);
            if (closeBracket < 0)
            {
                // Stray '<' with no '>' anywhere after it — not a tag marker, just text.
                i++;
                continue;
            }

            var inner = text[(i + 1)..closeBracket];

            if (inner.StartsWith('/'))
            {
                var closeName = inner[1..];
                if (!IsValidTagName(closeName))
                {
                    i++;
                    continue;
                }

                if (stack.Count == 0 || !string.Equals(stack.Peek().Name, closeName, StringComparison.OrdinalIgnoreCase))
                {
                    return Result<IReadOnlyList<TagToken>>.Failure(
                        ErrorCode.UnclosedTag,
                        $"Found closing tag '</{closeName}>' that does not match the currently open tag.");
                }

                var (openName, valueStart) = stack.Pop();
                var value = text[valueStart..i].Trim();
                tokens.Add(new TagToken(openName, value));
                i = closeBracket + 1;
                continue;
            }

            if (!IsValidTagName(inner))
            {
                i++;
                continue;
            }

            stack.Push((inner, closeBracket + 1));
            i = closeBracket + 1;
        }

        if (stack.Count > 0)
        {
            var unclosed = string.Join(", ", stack.Select(t => $"<{t.Name}>"));
            return Result<IReadOnlyList<TagToken>>.Failure(
                ErrorCode.UnclosedTag,
                $"Found opening tag(s) with no matching closing tag: {unclosed}.");
        }

        return Result<IReadOnlyList<TagToken>>.Success(tokens);
    }

    private static bool IsValidTagName(ReadOnlySpan<char> name)
    {
        if (name.IsEmpty || !(char.IsLetter(name[0]) || name[0] == '_'))
        {
            return false;
        }

        foreach (var c in name[1..])
        {
            if (!char.IsLetterOrDigit(c) && c != '_')
            {
                return false;
            }
        }

        return true;
    }
}
