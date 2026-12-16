using System.Text.Json.Serialization;

namespace API.Application.DTO.TInvest;

public class TInvestPositionsResponse
{
    [JsonPropertyName("accountId")] public string? AccountId { get; set; }
    [JsonPropertyName("money")] public TInvestMoneyValue[] Money { get; set; } = [];
    [JsonPropertyName("limitsLoadingInProgress")] public bool LimitsLoadingInProgress { get; set; }
}
