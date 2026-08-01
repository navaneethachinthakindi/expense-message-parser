namespace ExpenseMessageParser.Domain.Tokenizing;

public interface ITagTokenizer
{
    /// <summary>
    /// Scans free-form text for open/close tag pairs, including nested ones (e.g. an
    /// <c>&lt;expense&gt;</c> island wrapping <c>&lt;cost_centre&gt;</c>). Fails if any
    /// opening tag has no matching closing tag, or a closing tag doesn't match what's open.
    /// </summary>
    Result<IReadOnlyList<TagToken>> Tokenize(string text);
}
