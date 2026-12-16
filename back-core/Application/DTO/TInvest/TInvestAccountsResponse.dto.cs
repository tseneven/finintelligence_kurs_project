using System.Text.Json.Serialization;

namespace API.Application.DTO.TInvest;

public class TInvestAccountsResponse
{
    // Счета, доступные по токену.
    [JsonPropertyName("accounts")] public Account[] Accounts { get; set; } = [];
}
