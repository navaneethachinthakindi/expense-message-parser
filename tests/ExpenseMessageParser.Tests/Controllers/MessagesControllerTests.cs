using System.Net;
using System.Net.Http.Json;
using ExpenseMessageParser.Api.Contracts;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ExpenseMessageParser.Tests.Controllers;

public class MessagesControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public MessagesControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Parse_ValidExpenseMessage_ReturnsOkWithParsedFields()
    {
        var request = new ParseMessageRequest(
            "<expense><cost_centre>DEV632</cost_centre><total>35,000</total>" +
            "<payment_method>personal card</payment_method></expense>");

        var response = await _client.PostAsJsonAsync("/api/messages/parse", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ParsedMessageResponse>();
        body!.CostCentre.Should().Be("DEV632");
        body.Total.Should().Be(35000m);
    }

    [Fact]
    public async Task Parse_MessageMissingTotal_ReturnsUnprocessableEntityWithErrorCode()
    {
        var request = new ParseMessageRequest("<vendor>Seaside Steakhouse</vendor>");

        var response = await _client.PostAsJsonAsync("/api/messages/parse", request);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var body = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        body!.ErrorCode.Should().Be("MISSING_TOTAL");
    }

    [Fact]
    public async Task Parse_MessageWithUnclosedTag_ReturnsUnprocessableEntityWithErrorCode()
    {
        var request = new ParseMessageRequest("<total>35,000");

        var response = await _client.PostAsJsonAsync("/api/messages/parse", request);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var body = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        body!.ErrorCode.Should().Be("UNCLOSED_TAG");
    }

    [Fact]
    public async Task Parse_EmptyText_ReturnsBadRequest()
    {
        var request = new ParseMessageRequest("");

        var response = await _client.PostAsJsonAsync("/api/messages/parse", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
