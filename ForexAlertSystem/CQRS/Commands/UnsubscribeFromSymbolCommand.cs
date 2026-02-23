// Fired when user unsubscribes from a Forex symbol via SignalR hub.
// Saves the unsubscribe action to subscription_audits table in PostgreSQL.
using ForexAlertSystem.Data;
using ForexAlertSystem.Data.Entities;
using MediatR;

namespace ForexAlertSystem.CQRS.Commands;

public record UnsubscribeFromSymbolCommand(string UserId, string Symbol) : IRequest<Unit>;

public class UnsubscribeFromSymbolCommandHandler : IRequestHandler<UnsubscribeFromSymbolCommand, Unit>
{
    private readonly AppDbContext _db;

    public UnsubscribeFromSymbolCommandHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(UnsubscribeFromSymbolCommand request, CancellationToken cancellationToken)
    {
        var audit = new SubscriptionAudit
        {
            UserId = request.UserId,
            Symbol = request.Symbol,
            Action = "Unsubscribe",
            At = DateTime.UtcNow
        };

        _db.SubscriptionAudits.Add(audit);
        await _db.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}