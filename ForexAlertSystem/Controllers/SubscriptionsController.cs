// Returns full subscription audit history.
// Shows who subscribed to which Forex pair and when.
using ForexAlertSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForexAlertSystem.Controllers;

[ApiController]
[Route("api/subscriptions")]
[Authorize]
public class SubscriptionsController : ControllerBase
{
    private readonly AppDbContext _db;

    public SubscriptionsController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Get subscription audit log.
    /// Example: GET /api/subscriptions?userId=user-001
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetSubscriptions([FromQuery] string? userId)
    {
        var query = _db.SubscriptionAudits.AsQueryable();

        if (!string.IsNullOrEmpty(userId))
            query = query.Where(s => s.UserId == userId);

        var results = await query
            .OrderByDescending(s => s.At)
            .Take(200)
            .ToListAsync();

        return Ok(new { count = results.Count, subscriptions = results });
    }
}