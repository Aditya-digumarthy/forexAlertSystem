// This maps the JSON structure that Finnhub WebSocket sends us.
// Finnhub sends trade messages like:
// { "type": "trade", "data": [{ "s": "OANDA:EUR_USD", "p": 1.0823, "v": 1 }] }
// We map both the outer wrapper and inner data array.
using System.Text.Json.Serialization;

namespace ForexAlertSystem.Models;

// Outer wrapper that Finnhub sends
public class FinnhubMessage
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("data")]
    public List<FinnhubTradeData>? Data { get; set; }
}

// Individual trade data inside the message
public class FinnhubTradeData
{
    // Symbol e.g. "OANDA:EUR_USD"
    [JsonPropertyName("s")]
    public string Symbol { get; set; } = string.Empty;

    // Last price
    [JsonPropertyName("p")]
    public decimal Price { get; set; }

    // Volume
    [JsonPropertyName("v")]
    public decimal Volume { get; set; }

    // Timestamp from Finnhub (Unix milliseconds)
    [JsonPropertyName("t")]
    public long Timestamp { get; set; }
}