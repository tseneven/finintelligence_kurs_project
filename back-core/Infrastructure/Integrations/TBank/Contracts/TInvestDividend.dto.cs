using System.Text.Json.Serialization;

namespace API.Infrastructure.Integrations.TBank.Contracts;

public sealed class TInvestDividend
{
    // Сумма дивиденда на одну ценную бумагу с указанием валюты.
    [JsonPropertyName("dividendNet")] public TInvestMoneyValue? DividendNet { get; init; }
    // Дивидендная доходность, которую рассчитали Т-Инвестиции.
    [JsonPropertyName("yieldValue")] public TInvestQuotation? YieldValue { get; init; }
    // Дата объявления дивиденда в UTC.
    [JsonPropertyName("declaredDate")] public DateTimeOffset? DeclaredDate { get; init; }
    // Дата фиксации реестра для выплаты дивиденда в UTC.
    [JsonPropertyName("recordDate")] public DateTimeOffset? RecordDate { get; init; }
    // Дата выплаты дивиденда в UTC.
    [JsonPropertyName("paymentDate")] public DateTimeOffset? PaymentDate { get; init; }
    // Тип дивидендного события. Например, Regular Cash или Cancelled.
    [JsonPropertyName("dividendType")] public string? DividendType { get; init; }
}
