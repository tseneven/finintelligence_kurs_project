using System.Text.Json.Serialization;

namespace API.Application.DTO.TInvest;

public sealed class TInvestInstrumentResponse
{
    // Карточка запрошенного инструмента.
    [JsonPropertyName("instrument")] public required TInvestInstrument Instrument { get; init; }
}
