// This entity maps to the "price_ticks" table in PostgreSQL.
// It stores every live Forex price update received from Finnhub WebSocket.
// Notice we have bid and ask fields — these are specific to Forex trading.
// Bid = price buyer will pay, Ask = price seller will accept
namespace ForexAlertSystem.Data.Entities;

public class ForexPriceTick
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // Forex trading pair e.g. EUR/USD, GBP/USD
    public string Symbol { get; set; } = string.Empty;

    // The mid/last traded price
    public decimal Price { get; set; }

    // Bid price — highest price buyer is willing to pay
    public decimal Bid { get; set; }

    // Ask price — lowest price seller is willing to accept
    public decimal Ask { get; set; }

    // Exact UTC timestamp when this tick was received
    public DateTime Ts { get; set; } = DateTime.UtcNow;
}