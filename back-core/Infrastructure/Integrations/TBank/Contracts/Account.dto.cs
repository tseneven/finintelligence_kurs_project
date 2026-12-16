using System.Text.Json.Serialization;

namespace API.Infrastructure.Integrations.TBank.Contracts;

public class Account
{
    // ID брокерского счёта.
    [JsonPropertyName("id")] public required string Id { get; set; }

    // Тип счёта.
    [JsonPropertyName("type")] public required string Type { get; set; }

    // Название счёта.
    [JsonPropertyName("name")] public string? Name { get; set; }

    // Статус счёта.
    [JsonPropertyName("status")] public string? Status { get; set; }

    // Дата открытия.
    [JsonPropertyName("openedDate")] public DateTime OpenedDate { get; set; }

    // Дата закрытия, если указана.
    [JsonPropertyName("closedDate")] public DateTimeOffset? ClosedDate { get; set; }

    // Уровень доступа к счёту.
    [JsonPropertyName("accessLevel")] public string? AccessLevel { get; set; }
}
