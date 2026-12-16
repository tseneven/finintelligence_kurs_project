using System.Text.Json.Serialization;

namespace API.Infrastructure.Integrations.TBank.Contracts;

internal sealed class TInvestPaymentCalendarRequest
{
    public TInvestPaymentCalendarRequest(string instrumentId, DateTimeOffset? from, DateTimeOffset? to)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instrumentId);
        if (from is { } start && to is { } end)
            ArgumentOutOfRangeException.ThrowIfLessThan(end, start, nameof(to));

        InstrumentId = instrumentId.Trim();
        From = from?.UtcDateTime;
        To = to?.UtcDateTime;
    }

    // Идентификатор инструмента. API принимает UID, FIGI или тикер с кодом секции через подчёркивание.
    [JsonPropertyName("instrumentId")] public string InstrumentId { get; }
    // Начало диапазона в UTC. Для дивидендов фильтр по дате реестра, для купонов — по дате выплаты.
    [JsonPropertyName("from"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? From { get; }

    // Конец того же диапазона в UTC.
    [JsonPropertyName("to"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? To { get; }
}
