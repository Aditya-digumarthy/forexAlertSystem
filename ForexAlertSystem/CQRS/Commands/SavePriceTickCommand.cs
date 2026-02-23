// This command fires every time we receive a new Forex price from Finnhub.
// It saves the price tick permanently to PostgreSQL via MediatR.
// We store bid and ask separately — critical for Forex trading analysis.
using ForexAlertSystem.Data;
using ForexAlertSystem.Data.Entities;
using MediatR;

namespace ForexAlertSystem.CQRS.Commands;

public record SavePriceTickCommand(
    string Symbol,
    decimal Price,
    decimal Bid,
    decimal Ask) : IRequest<Unit>;

public class SavePriceTickCommandHandler : IRequestHandler<SavePriceTickCommand, Unit>
{
    private readonly AppDbContext _db;

    public SavePriceTickCommandHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(SavePriceTickCommand request, CancellationToken cancellationToken)
    {
        var tick = new ForexPriceTick
        {
            Symbol = request.Symbol,
            Price = request.Price,
            Bid = request.Bid,
            Ask = request.Ask,
            Ts = DateTime.UtcNow
        };

        _db.PriceTicks.Add(tick);
        await _db.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}