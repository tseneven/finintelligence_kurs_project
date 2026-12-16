using System.Text.Json.Serialization;

namespace API.Application.DTO.TInvest;

public sealed class TInvestDividendsResponse
{
    // Дивидендные события за запрошенный период.
    [JsonPropertyName("dividends")] public TInvestDividend[] Dividends { get; init; } = [];
}
