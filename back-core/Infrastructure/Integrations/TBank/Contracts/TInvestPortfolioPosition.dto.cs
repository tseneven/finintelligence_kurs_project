using System.Text.Json.Serialization;

namespace API.Infrastructure.Integrations.TBank.Contracts;

public class TInvestPortfolioPosition
{
    // FIGI инструмента.
    [JsonPropertyName("figi")] public string? Figi { get; set; }

    // UID инструмента.
    [JsonPropertyName("instrumentUid")] public string? InstrumentUid { get; set; }

    // UID позиции.
    [JsonPropertyName("positionUid")] public string? PositionUid { get; set; }

    // Тикер инструмента.
    [JsonPropertyName("ticker")] public string? Ticker { get; set; }

    // Код секции торгов.
    [JsonPropertyName("classCode")] public string? ClassCode { get; set; }

    // Тип инструмента.
    [JsonPropertyName("instrumentType")] public string? InstrumentType { get; set; }

    // Количество в штуках.
    [JsonPropertyName("quantity")] public TInvestQuotation? Quantity { get; set; }

    // Средняя цена покупки.
    [JsonPropertyName("averagePositionPrice")] public TInvestMoneyValue? AveragePositionPrice { get; set; }

    // Текущая цена за штуку.
    [JsonPropertyName("currentPrice")] public TInvestMoneyValue? CurrentPrice { get; set; }

    // Признак блокировки.
    [JsonPropertyName("blocked")] public bool Blocked { get; set; }
}
