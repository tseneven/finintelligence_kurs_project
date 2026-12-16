using System.Text.Json.Serialization;

namespace API.Infrastructure.Integrations.TBank.Contracts;

internal sealed class TInvestInstrumentRequest
{
    // Идентификатор инструмента. Передаём UID или FIGI.
    [JsonPropertyName("id")] public required string Id { get; init; }
    // Тип переданного идентификатора.
    [JsonPropertyName("idType")] public required string IdType { get; init; }
}
