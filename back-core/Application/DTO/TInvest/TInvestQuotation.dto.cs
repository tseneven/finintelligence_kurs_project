using System.Text.Json.Serialization;
using API.Application.Services.TBankIntegration;

namespace API.Application.DTO.TInvest;

public class TInvestQuotation
{
    // Целая часть строкой.
    [JsonPropertyName("units")] public string? Units { get; set; }

    // Дробная часть в миллиардных долях.
    [JsonPropertyName("nano")] public int Nano { get; set; }

    public decimal ToDecimal() => TInvestNumbers.ToDecimal(Units, Nano);
}
