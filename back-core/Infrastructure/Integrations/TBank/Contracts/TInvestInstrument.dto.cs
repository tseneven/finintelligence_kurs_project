using System.Text.Json.Serialization;

namespace API.Infrastructure.Integrations.TBank.Contracts;

public sealed class TInvestInstrument
{
    // Уникальный идентификатор инструмента в Т-Инвестициях.
    [JsonPropertyName("uid")] public string? Uid { get; init; }
    // FIGI инструмента, если он присвоен.
    [JsonPropertyName("figi")] public string? Figi { get; init; }
    // Название инструмента.
    [JsonPropertyName("name")] public required string Name { get; init; }
}
