// FinnhubIngestService connects to Finnhub WebSocket API and receives
// live Forex price updates continuously.
// It updates the in-memory cache AND persists every tick to PostgreSQL.
// Finnhub requires an API key and symbol subscription messages.
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using ForexAlertSystem.CQRS.Commands;
using ForexAlertSystem.Models;
using MediatR;

namespace ForexAlertSystem.Services;

public class FinnhubIngestService : BackgroundService
{
    private readonly ILogger<FinnhubIngestService> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _config;

    // Shared in-memory cache — CryptoBroadcastService reads from here
    // Key = symbol (EURUSD), Value = (Price, Bid, Ask)
    public static readonly ConcurrentDictionary<string, (decimal Price, decimal Bid, decimal Ask)>
        LatestPrices = new();

    // Finnhub WebSocket URL
    private const string FinnhubWsUrl = "wss://ws.finnhub.io";

    // Forex pairs we want to track — using OANDA provider format
    private static readonly Dictionary<string, string> WatchedSymbols = new()
    {
        { "OANDA:EUR_USD", "EURUSD" },
        { "OANDA:GBP_USD", "GBPUSD" },
        { "OANDA:USD_JPY", "USDJPY" },
        { "OANDA:USD_CHF", "USDCHF" },
        { "OANDA:AUD_USD", "AUDUSD" }
    };

    public FinnhubIngestService(
        ILogger<FinnhubIngestService> logger,
        IServiceScopeFactory scopeFactory,
        IConfiguration config)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _config = config;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Keep reconnecting if WebSocket drops
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConnectAndIngest(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Finnhub WebSocket error. Reconnecting in 5s...");
                await Task.Delay(5000, stoppingToken);
            }
        }
    }

    private async Task ConnectAndIngest(CancellationToken stoppingToken)
    {
        var apiKey = _config["Finnhub:ApiKey"];
        var url = $"{FinnhubWsUrl}?token={apiKey}";

        using var ws = new ClientWebSocket();
        await ws.ConnectAsync(new Uri(url), stoppingToken);
        _logger.LogInformation("Connected to Finnhub WebSocket");

        // Subscribe to each Forex symbol by sending subscription messages
        // Finnhub requires this — unlike Binance which streams everything
        foreach (var symbol in WatchedSymbols.Keys)
        {
            var subscribeMsg = JsonSerializer.Serialize(new
            {
                type = "subscribe",
                symbol = symbol
            });

            var bytes = Encoding.UTF8.GetBytes(subscribeMsg);
            await ws.SendAsync(
                new ArraySegment<byte>(bytes),
                WebSocketMessageType.Text,
                true,
                stoppingToken);

            _logger.LogInformation("Subscribed to Finnhub symbol: {Symbol}", symbol);
        }

        var buffer = new byte[32 * 1024]; // 32KB buffer

        while (ws.State == WebSocketState.Open && !stoppingToken.IsCancellationRequested)
        {
            var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), stoppingToken);

            if (result.MessageType == WebSocketMessageType.Close)
            {
                _logger.LogWarning("Finnhub WebSocket closed by server");
                break;
            }

            var json = Encoding.UTF8.GetString(buffer, 0, result.Count);
            await ProcessMessage(json, stoppingToken);
        }
    }

    private async Task ProcessMessage(string json, CancellationToken stoppingToken)
    {
        try
        {
            var message = JsonSerializer.Deserialize<FinnhubMessage>(json);

            // Only process trade messages, ignore ping/other messages
            if (message?.Type != "trade" || message.Data == null) return;

            using var scope = _scopeFactory.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            foreach (var trade in message.Data)
            {
                // Map Finnhub symbol format to our clean format
                if (!WatchedSymbols.TryGetValue(trade.Symbol, out var cleanSymbol))
                    continue;

                // Finnhub trade data gives us price
                // Bid and Ask are simulated as slight spread around price
                // In production you would use Finnhub REST API for bid/ask
                var bid = Math.Round(trade.Price - 0.0001m, 5);
                var ask = Math.Round(trade.Price + 0.0001m, 5);

                // Update in-memory cache
                LatestPrices[cleanSymbol] = (trade.Price, bid, ask);

                // Persist to PostgreSQL via MediatR CQRS command
                await mediator.Send(
                    new SavePriceTickCommand(cleanSymbol, trade.Price, bid, ask),
                    stoppingToken);

                _logger.LogDebug("Received {Symbol} price: {Price}", cleanSymbol, trade.Price);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process Finnhub message: {Json}", json);
        }
    }
}