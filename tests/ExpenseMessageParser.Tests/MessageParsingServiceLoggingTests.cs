using ExpenseMessageParser.Application;
using ExpenseMessageParser.Domain.Tax;
using ExpenseMessageParser.Domain.Tokenizing;
using ExpenseMessageParser.Domain.Validation;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Xunit;

namespace ExpenseMessageParser.Tests;

public class MessageParsingServiceLoggingTests
{
    private readonly RecordingLogger<MessageParsingService> _logger = new();

    private MessageParsingService CreateSut() => new(
        new TagTokenizer(),
        new IValidationRule[] { new MissingTotalRule() },
        new PercentageTaxCalculator(0.15m),
        _logger);

    [Fact]
    public void Parse_RejectedMessage_LogsAWarningWithTheErrorCode()
    {
        CreateSut().Parse("<vendor>Seaside Steakhouse</vendor>");

        _logger.Entries.Should().Contain(e =>
            e.Level == LogLevel.Warning && e.Message.Contains("MissingTotal"));
    }

    [Fact]
    public void Parse_SuccessfulMessage_LogsAnInformationEntry()
    {
        CreateSut().Parse("<total>1,150</total><cost_centre>DEV632</cost_centre>");

        _logger.Entries.Should().Contain(e =>
            e.Level == LogLevel.Information && e.Message.Contains("DEV632"));
    }

    [Fact]
    public void Parse_NeverLogsTheRawMessageText()
    {
        const string sensitiveText = "<total>1,150</total><description>super secret detail</description>";

        CreateSut().Parse(sensitiveText);

        _logger.Entries.Should().NotContain(e => e.Message.Contains("super secret detail"));
    }

    /// <summary>Minimal in-memory <see cref="ILogger{T}"/> test double — captures level + formatted message.</summary>
    private sealed class RecordingLogger<T> : ILogger<T>
    {
        public List<(LogLevel Level, string Message)> Entries { get; } = new();

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            Entries.Add((logLevel, formatter(state, exception)));
        }
    }
}
