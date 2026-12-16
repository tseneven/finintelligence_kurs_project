using System.Text.Json.Serialization;

namespace API.Infrastructure.Integrations.TBank.Contracts;

public class TInvestPortfolioResponse
{
    // ID счёта портфеля.
    [JsonPropertyName("accountId")] public string? AccountId { get; set; }

    // Позиции портфеля.
    [JsonPropertyName("positions")] public TInvestPortfolioPosition[] Positions { get; set; } = [];
}
