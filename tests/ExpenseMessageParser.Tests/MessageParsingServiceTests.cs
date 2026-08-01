using ExpenseMessageParser.Application;
using ExpenseMessageParser.Domain.Tax;
using ExpenseMessageParser.Domain.Tokenizing;
using ExpenseMessageParser.Domain.Validation;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ExpenseMessageParser.Tests;

/// <summary>
/// Orchestration tests using the two sample messages from the challenge PDF verbatim,
/// plus the documented edge cases (missing cost centre, unclosed tag, non-numeric total).
/// </summary>
public class MessageParsingServiceTests
{
    private readonly MessageParsingService _sut = new(
        new TagTokenizer(),
        new IValidationRule[] { new MissingTotalRule() },
        new PercentageTaxCalculator(0.15m),
        NullLogger<MessageParsingService>.Instance);

    private const string ExpenseIslandMessage =
        "Hi Patricia,\n" +
        "Please create an expense claim for the below. Relevant details are marked up as requested...\n\n" +
        "<expense><cost_centre>DEV632</cost_centre><total>35,000</total>" +
        "<payment_method>personal card</payment_method></expense>";

    private const string ReservationMessage =
        "Hi Maria,\n\n" +
        "Please create a reservation for 10 at the <vendor>Seaside Steakhouse</vendor> for our " +
        "<description>development team's project end celebration</description> on " +
        "<date>27 April 2022</date> at 7.30pm.\n\n" +
        "Regards,\nWilliam";

    [Fact]
    public void Parse_ExpenseIslandMessage_ExtractsAllFieldsAndCalculatesTax()
    {
        var result = _sut.Parse(ExpenseIslandMessage);

        result.IsSuccess.Should().BeTrue();
        var message = result.Value!;
        message.CostCentre.Should().Be("DEV632");
        message.PaymentMethod.Should().Be("personal card");
        message.Total.Should().Be(35000m);
        message.TotalExcludingTax.Should().Be(30434.78m);
        message.SalesTax.Should().Be(4565.22m);
    }

    [Fact]
    public void Parse_ReservationMessageWithoutTotal_IsRejected()
    {
        var result = _sut.Parse(ReservationMessage);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCode.MissingTotal);
    }

    [Fact]
    public void Parse_MissingCostCentre_DefaultsToUnknown()
    {
        const string text = "<total>1,150</total><payment_method>personal card</payment_method>";

        var result = _sut.Parse(text);

        result.IsSuccess.Should().BeTrue();
        result.Value!.CostCentre.Should().Be("UNKNOWN");
    }

    [Fact]
    public void Parse_UnclosedTagAnywhereInMessage_IsRejectedEvenIfOtherFieldsAreValid()
    {
        const string text = "<total>1,150<payment_method>personal card</payment_method>";

        var result = _sut.Parse(text);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCode.UnclosedTag);
    }

    [Fact]
    public void Parse_CombinedMessage_ExtractsFieldsFromBothIslandsIntoOneResult()
    {
        var combined = ExpenseIslandMessage + "\n\n" + ReservationMessage;

        var result = _sut.Parse(combined);

        result.IsSuccess.Should().BeTrue();
        var message = result.Value!;
        message.CostCentre.Should().Be("DEV632");
        message.AdditionalFields.Should().ContainKey("vendor").WhoseValue.Should().Be("Seaside Steakhouse");
        message.AdditionalFields.Should().ContainKey("description");
        message.AdditionalFields.Should().ContainKey("date");
        message.AdditionalFields.Should().NotContainKey("expense");
    }

    [Fact]
    public void Parse_NonNumericTotal_IsRejected()
    {
        const string text = "<total>not-a-number</total>";

        var result = _sut.Parse(text);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCode.MissingTotal);
    }

    [Fact]
    public void Parse_NegativeTotal_IsRejected()
    {
        const string text = "<total>-500</total>";

        var result = _sut.Parse(text);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCode.MissingTotal);
    }
}
