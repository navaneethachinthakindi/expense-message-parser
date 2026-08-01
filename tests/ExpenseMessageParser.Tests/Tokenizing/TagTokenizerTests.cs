using ExpenseMessageParser.Domain.Tokenizing;
using ExpenseMessageParser.Domain.Validation;
using FluentAssertions;
using Xunit;

namespace ExpenseMessageParser.Tests.Tokenizing;

public class TagTokenizerTests
{
    private readonly TagTokenizer _sut = new();

    [Fact]
    public void Tokenize_SingleTagPair_ReturnsToken()
    {
        var result = _sut.Tokenize("<vendor>Seaside Steakhouse</vendor>");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().ContainSingle()
            .Which.Should().Be(new TagToken("vendor", "Seaside Steakhouse"));
    }

    [Fact]
    public void Tokenize_SiblingTagPairs_ReturnsAllTokens()
    {
        const string text =
            "<vendor>Seaside Steakhouse</vendor> for our " +
            "<description>project end celebration</description> on <date>27 April 2022</date>";

        var result = _sut.Tokenize(text);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(new[]
        {
            new TagToken("vendor", "Seaside Steakhouse"),
            new TagToken("description", "project end celebration"),
            new TagToken("date", "27 April 2022")
        });
    }

    [Fact]
    public void Tokenize_NestedTagPairs_ReturnsBothOuterAndInnerTokens()
    {
        const string text =
            "<expense><cost_centre>DEV632</cost_centre><total>35,000</total>" +
            "<payment_method>personal card</payment_method></expense>";

        var result = _sut.Tokenize(text);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Contain(new TagToken("cost_centre", "DEV632"));
        result.Value.Should().Contain(new TagToken("total", "35,000"));
        result.Value.Should().Contain(new TagToken("payment_method", "personal card"));
        result.Value.Should().Contain(t => t.Name == "expense");
    }

    [Fact]
    public void Tokenize_IsCaseInsensitiveForTagNames()
    {
        var result = _sut.Tokenize("<Vendor>Seaside Steakhouse</VENDOR>");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().ContainSingle().Which.Value.Should().Be("Seaside Steakhouse");
    }

    [Fact]
    public void Tokenize_UnclosedOpeningTag_ReturnsUnclosedTagFailure()
    {
        var result = _sut.Tokenize("<total>35,000");

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCode.UnclosedTag);
    }

    [Fact]
    public void Tokenize_MismatchedClosingTag_ReturnsUnclosedTagFailure()
    {
        var result = _sut.Tokenize("<total>35,000</cost_centre>");

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCode.UnclosedTag);
    }

    [Fact]
    public void Tokenize_PlainTextWithNoTags_ReturnsEmptyTokenList()
    {
        var result = _sut.Tokenize("Hi Patricia, please see below.");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public void Tokenize_TrimsWhitespaceAndNewlinesFromValues()
    {
        var result = _sut.Tokenize(
            "<description>\n   development team's project end celebration   \n</description>");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().ContainSingle()
            .Which.Value.Should().Be("development team's project end celebration");
    }
}
