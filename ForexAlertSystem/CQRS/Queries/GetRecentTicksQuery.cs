// Read-only query that fetches last N Forex price ticks for a symbol.
// Used by GET /api/ticks/{symbol}?limit=50
// Returns price, bid, ask history for analysis.
using ForexAlertSystem.Data;
using ForexAlertSystem.Data.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ForexAlertSystem.CQRS.Queries;

public record GetRecentTicksQuery(string Symbol, int Limit) : IRequest<List<ForexPriceTick>>;

public class GetRecentTicksQueryHandler : IRequestHandler<GetRecentTicksQuery, List<ForexPriceTick>>
{
    private readonly AppDbContext _db;

    public GetRecentTicksQueryHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ForexPriceTick>> Handle(
        GetRecentTicksQuery request,
        CancellationToken cancellationToken)
    {
        return await _db.PriceTicks
            .Where(t => t.Symbol == request.Symbol.ToUpper())
            .OrderByDescending(t => t.Ts)
            .Take(request.Limit)
            .ToListAsync(cancellationToken);
    }
}