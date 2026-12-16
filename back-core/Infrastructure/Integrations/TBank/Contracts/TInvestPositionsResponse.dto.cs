using System.Text.Json.Serialization;

namespace API.Infrastructure.Integrations.TBank.Contracts;

public class TInvestPositionsResponse
{
    // ID брокерского счёта, по которому вернули позиции.
    [JsonPropertyName("accountId")] public string? AccountId { get; set; }
    // Денежные остатки по валютам.
    [JsonPropertyName("money")] public TInvestMoneyValue[] Money { get; set; } = [];
    // Признак того, что лимиты по счёту ещё загружаются.
    [JsonPropertyName("limitsLoadingInProgress")] public bool LimitsLoadingInProgress { get; set; }
}
