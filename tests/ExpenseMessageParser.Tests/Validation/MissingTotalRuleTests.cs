using ExpenseMessageParser.Domain.Tokenizing;
using ExpenseMessageParser.Domain.Validation;
using FluentAssertions;
using Xunit;

namespace ExpenseMessageParser.Tests.Validation;

public class MissingTotalRuleTests
{
    private readonly MissingTotalRule _sut = new();

    [Fact]
    public void Evaluate_TotalPresent_ReturnsValid()
    {
        var context = new ValidationContext(new[] { new TagToken("total", "35,000") });

        var result = _sut.Evaluate(context);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Evaluate_TotalMissing_ReturnsMissingTotalError()
    {
        var context = new ValidationContext(new[] { new TagToken("vendor", "Seaside Steakhouse") });

        var result = _sut.Evaluate(context);

        result.IsValid.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCode.MissingTotal);
    }

    [Fact]
    public void Evaluate_TotalTagPresentButBlank_ReturnsMissingTotalError()
    {
        var context = new ValidationContext(new[] { new TagToken("total", "   ") });

        var result = _sut.Evaluate(context);

        result.IsValid.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCode.MissingTotal);
    }
}
