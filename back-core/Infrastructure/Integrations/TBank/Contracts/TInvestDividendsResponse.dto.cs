using System.Text.Json.Serialization;

namespace API.Infrastructure.Integrations.TBank.Contracts;

public sealed class TInvestDividendsResponse
{
    // Дивидендные события за запрошенный период.
    [JsonPropertyName("dividends")] public TInvestDividend[] Dividends { get; init; } = [];
}
