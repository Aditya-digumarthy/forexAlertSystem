// Fired when user subscribes to a Forex symbol via SignalR hub.
// Saves the subscribe action to subscription_audits table in PostgreSQL.
using ForexAlertSystem.Data;
using ForexAlertSystem.Data.Entities;
using MediatR;

namespace ForexAlertSystem.CQRS.Commands;

public record SubscribeToSymbolCommand(string UserId, string Symbol) : IRequest<Unit>;

public class SubscribeToSymbolCommandHandler : IRequestHandler<SubscribeToSymbolCommand, Unit>
{
    private readonly AppDbContext _db;

    public SubscribeToSymbolCommandHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(SubscribeToSymbolCommand request, CancellationToken cancellationToken)
    {
        var audit = new SubscriptionAudit
        {
            UserId = request.UserId,
            Symbol = request.Symbol,
            Action = "Subscribe",
            At = DateTime.UtcNow
        };

        _db.SubscriptionAudits.Add(audit);
        await _db.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}