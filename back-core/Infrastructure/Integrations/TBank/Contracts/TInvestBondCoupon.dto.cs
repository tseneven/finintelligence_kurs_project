using System.Text.Json.Serialization;

namespace API.Infrastructure.Integrations.TBank.Contracts;

public sealed class TInvestBondCoupon
{
    // Порядковый номер купона по выпуску облигации.
    [JsonPropertyName("couponNumber")] public long? CouponNumber { get; init; }
    // Сумма купона на одну облигацию с указанием валюты.
    [JsonPropertyName("payOneBond")] public TInvestMoneyValue? PayOneBond { get; init; }
    // Дата выплаты купона в UTC.
    [JsonPropertyName("couponDate")] public DateTimeOffset? CouponDate { get; init; }
    // Дата начала купонного периода.
    [JsonPropertyName("couponStartDate")] public DateTimeOffset? CouponStartDate { get; init; }
    // Дата окончания купонного периода.
    [JsonPropertyName("couponEndDate")] public DateTimeOffset? CouponEndDate { get; init; }
    // Длительность купонного периода в днях.
    [JsonPropertyName("couponPeriod")] public int? CouponPeriod { get; init; }
}
