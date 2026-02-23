// ForexHub is the real-time communication center for Forex prices.
// Each Forex pair (EURUSD, GBPUSD) gets its own SignalR group.
// Only JWT authenticated users can connect and subscribe.
using ForexAlertSystem.CQRS.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ForexAlertSystem.Hubs;

[Authorize]
public class ForexHub : Hub
{
    private readonly IMediator _mediator;
    private readonly ILogger<ForexHub> _logger;

    public ForexHub(IMediator mediator, ILogger<ForexHub> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        var userId = Context.UserIdentifier ?? "anonymous";
        _logger.LogInformation("Client connected: {ConnectionId}, User: {UserId}",
            Context.ConnectionId, userId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation("Client disconnected: {ConnectionId}, Reason: {Reason}",
            Context.ConnectionId, exception?.Message ?? "clean disconnect");
        await base.OnDisconnectedAsync(exception);
    }

    // Client calls this to start receiving Forex updates for a symbol
    // e.g., connection.invoke("SubscribeToSymbol", "EURUSD")
    public async Task SubscribeToSymbol(string symbol)
    {
        var upperSymbol = symbol.ToUpper();
        var userId = Context.UserIdentifier ?? "anonymous";

        await Groups.AddToGroupAsync(Context.ConnectionId, upperSymbol);
        await _mediator.Send(new SubscribeToSymbolCommand(userId, upperSymbol));

        _logger.LogInformation("User {UserId} subscribed to Forex pair {Symbol}",
            userId, upperSymbol);

        await Clients.Caller.SendAsync("Subscribed", upperSymbol);
    }

    // Client calls this to stop receiving updates for a symbol
    public async Task UnsubscribeFromSymbol(string symbol)
    {
        var upperSymbol = symbol.ToUpper();
        var userId = Context.UserIdentifier ?? "anonymous";

        await Groups.RemoveFromGroupAsync(Context.ConnectionId, upperSymbol);
        await _mediator.Send(new UnsubscribeFromSymbolCommand(userId, upperSymbol));

        _logger.LogInformation("User {UserId} unsubscribed from Forex pair {Symbol}",
            userId, upperSymbol);

        await Clients.Caller.SendAsync("Unsubscribed", upperSymbol);
    }
}