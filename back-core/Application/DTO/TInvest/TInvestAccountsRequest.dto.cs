using System.Text.Json.Serialization;

namespace API.Application.DTO.TInvest;

public class TInvestAccountsRequest
{
    // Фильтр по статусу счёта.
    [JsonPropertyName("status")] public required string Status { get; init; }
}
