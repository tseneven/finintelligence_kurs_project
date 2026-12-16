using System.Text.Json.Serialization;

namespace API.Infrastructure.Integrations.TBank.Contracts;

public class TInvestAccountsRequest
{
    // Фильтр по статусу счёта.
    [JsonPropertyName("status")] public required string Status { get; init; }
}
