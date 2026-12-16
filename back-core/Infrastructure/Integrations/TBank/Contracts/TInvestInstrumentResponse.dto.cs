using System.Text.Json.Serialization;

namespace API.Infrastructure.Integrations.TBank.Contracts;

public sealed class TInvestInstrumentResponse
{
    // Карточка запрошенного инструмента.
    [JsonPropertyName("instrument")] public required TInvestInstrument Instrument { get; init; }
}
