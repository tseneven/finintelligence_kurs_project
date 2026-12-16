using System.Text.Json.Serialization;

namespace API.Infrastructure.Integrations.TBank.Contracts;

public class TInvestMoneyValue : TInvestQuotation
{
    // Код валюты ISO 4217.
    [JsonPropertyName("currency")] public string? Currency { get; set; }
}
