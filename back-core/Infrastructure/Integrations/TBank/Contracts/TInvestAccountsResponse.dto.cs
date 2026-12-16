using System.Text.Json.Serialization;

namespace API.Infrastructure.Integrations.TBank.Contracts;

public class TInvestAccountsResponse
{
    // Счета, доступные по токену.
    [JsonPropertyName("accounts")] public Account[] Accounts { get; set; } = [];
}
