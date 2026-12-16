using System.Text.Json.Serialization;

namespace API.Application.DTO.TInvestController;

public class PortfolioSnapshotDto
{
    [JsonPropertyName("id")] public int Id { get; init; }
    [JsonPropertyName("brokerAccountId")] public required string BrokerAccountId { get; init; }
    [JsonPropertyName("creationTime")] public DateTimeOffset CreationTime { get; init; }
    [JsonPropertyName("currency")] public required string Currency { get; init; }
    [JsonPropertyName("cashBalance")] public decimal CashBalance { get; init; }
    [JsonPropertyName("positions")] public required PortfolioSnapshotPositionDto[] Positions { get; init; }
}
