using System.Text.Json.Serialization;
using API.Infrastructure.Integrations.TBank;

namespace API.Infrastructure.Integrations.TBank.Contracts;

public class TInvestQuotation
{
    // Целая часть строкой.
    [JsonPropertyName("units")] public string? Units { get; set; }

    // Дробная часть в миллиардных долях.
    [JsonPropertyName("nano")] public int Nano { get; set; }

    public decimal ToDecimal() => TInvestNumbers.ToDecimal(Units, Nano);
}
