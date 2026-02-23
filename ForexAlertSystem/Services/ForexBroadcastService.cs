// ForexBroadcastService runs every 500ms and pushes latest Forex prices
// from in-memory cache to all SignalR group subscribers.
// Completely decoupled from ingestion — ingestion and broadcast run independently.
using ForexAlertSystem.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace ForexAlertSystem.Services;

public class ForexBroadcastService : BackgroundService
{
    private readonly IHubContext<ForexHub> _hubContext;
    private readonly ILogger<ForexBroadcastService> _logger;

    private static readonly TimeSpan BroadcastInterval = TimeSpan.FromMilliseconds(500);

    public ForexBroadcastService(
        IHubContext<ForexHub> hubContext,
        ILogger<ForexBroadcastService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ForexBroadcastService started — broadcasting every 500ms");

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(BroadcastInterval, stoppingToken);
            await BroadcastPrices(stoppingToken);
        }
    }

    private async Task BroadcastPrices(CancellationToken stoppingToken)
    {
        var prices = FinnhubIngestService.LatestPrices;

        if (prices.IsEmpty) return;

        foreach (var (symbol, data) in prices)
        {
            // Broadcast to SignalR group named after symbol
            // Only clients subscribed to this symbol will receive it
            await _hubContext.Clients.Group(symbol).SendAsync(
                "PriceUpdate",
                new
                {
                    symbol,
                    data.Price,
                    data.Bid,
                    data.Ask,
                    spread = Math.Round(data.Ask - data.Bid, 5),
                    timestamp = DateTime.UtcNow
                },
                stoppingToken);

            _logger.LogDebug("Broadcast {Symbol} Price:{Price} Bid:{Bid} Ask:{Ask}",
                symbol, data.Price, data.Bid, data.Ask);
        }
    }
}