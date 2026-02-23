// Returns recent Forex price history including bid and ask.
// Uses MediatR Query pattern — clean CQRS separation.
using ForexAlertSystem.CQRS.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ForexAlertSystem.Controllers;

[ApiController]
[Route("api/ticks")]
[Authorize]
public class TicksController : ControllerBase
{
    private readonly IMediator _mediator;

    public TicksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get last N Forex price ticks for a symbol.
    /// Example: GET /api/ticks/EURUSD?limit=50
    /// </summary>
    [HttpGet("{symbol}")]
    public async Task<IActionResult> GetRecentTicks(
        string symbol,
        [FromQuery] int limit = 50)
    {
        if (limit > 500) limit = 500;

        var ticks = await _mediator.Send(new GetRecentTicksQuery(symbol, limit));

        return Ok(new
        {
            symbol = symbol.ToUpper(),
            count = ticks.Count,
            ticks
        });
    }
}