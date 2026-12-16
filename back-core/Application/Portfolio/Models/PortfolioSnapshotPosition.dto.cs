using System.Text.Json.Serialization;
using API.Infrastructure.Persistence.Entities;

namespace API.Application.Portfolio.Models;

public class PortfolioSnapshotPositionDto
{
    [JsonPropertyName("id")] public int Id { get; init; }
    [JsonPropertyName("brokerInstrumentUid")] public required string BrokerInstrumentUid { get; init; }
    [JsonPropertyName("ticker")] public required string Ticker { get; init; }
    [JsonPropertyName("name")] public string? Name { get; init; }
    [JsonPropertyName("type")] public PortfolioPositionType Type { get; init; }
    [JsonPropertyName("currency")] public required string Currency { get; init; }
    [JsonPropertyName("quantity")] public decimal Quantity { get; init; }
    [JsonPropertyName("averagePurchasePrice")] public decimal? AveragePurchasePrice { get; init; }
}
