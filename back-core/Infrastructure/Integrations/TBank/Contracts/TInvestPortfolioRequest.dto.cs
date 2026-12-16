using System.Text.Json.Serialization;

namespace API.Infrastructure.Integrations.TBank.Contracts;

public class TInvestPortfolioRequest
{
    // ID счёта для запроса портфеля.
    [JsonPropertyName("accountId")] public required string AccountId { get; set; }
}
