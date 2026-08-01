using ExpenseMessageParser.Api.Contracts;
using ExpenseMessageParser.Application;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseMessageParser.Api.Controllers;

/// <summary>Thin HTTP boundary: translates requests/responses, delegates all logic to the service.</summary>
[ApiController]
[Route("api/messages")]
public sealed class MessagesController : ControllerBase
{
    private readonly IMessageParsingService _messageParsingService;

    public MessagesController(IMessageParsingService messageParsingService)
    {
        _messageParsingService = messageParsingService;
    }

    [HttpPost("parse")]
    [ProducesResponseType(typeof(ParsedMessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public IActionResult Parse([FromBody] ParseMessageRequest? request)
    {
        if (string.IsNullOrWhiteSpace(request?.Text))
        {
            return BadRequest(new ErrorResponse("EMPTY_TEXT", "The request must include a non-empty 'text' field."));
        }

        var result = _messageParsingService.Parse(request.Text);

        if (!result.IsSuccess)
        {
            return UnprocessableEntity(new ErrorResponse(result.ErrorCode.ToWireFormat(), result.ErrorMessage!));
        }

        var message = result.Value!;
        var response = new ParsedMessageResponse(
            message.CostCentre,
            message.Total,
            message.SalesTax,
            message.TotalExcludingTax,
            message.PaymentMethod,
            message.AdditionalFields);

        return Ok(response);
    }
}
