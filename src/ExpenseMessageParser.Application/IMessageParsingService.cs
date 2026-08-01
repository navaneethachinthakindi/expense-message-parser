using ExpenseMessageParser.Domain;

namespace ExpenseMessageParser.Application;

public interface IMessageParsingService
{
    Result<ParsedExpenseMessage> Parse(string text);
}
