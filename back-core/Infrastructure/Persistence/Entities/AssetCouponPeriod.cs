using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Persistence.Entities;

[Table("asset_coupon_periods")]
public class AssetCouponPeriod : StandardEntity
{
    [Column("id")]
    public override int Id { get; set; }

    [Column("asset_instrument_id")]
    public int AssetInstrumentId { get; set; }

    [Column("amount"), Precision(28, 9)]
    public decimal Amount { get; set; }

    [Column("currency"), MaxLength(3)]
    public required string Currency { get; set; }

    [Column("start_date")]
    public DateOnly StartDate { get; set; }

    [Column("end_date")]
    public DateOnly EndDate { get; set; }

    [Column("payment_frequency")]
    public CouponPaymentFrequency PaymentFrequency { get; set; }

    [Column("sync_date")]
    public DateTimeOffset SyncDate { get; set; }

    public AssetInstrument AssetInstrument { get; set; } = null!;
}

[JsonConverter(typeof(JsonStringEnumConverter<CouponPaymentFrequency>))]
public enum CouponPaymentFrequency : short
{
    [JsonStringEnumMemberName("unknown")]
    Unknown = 0,       // Периодичность неизвестна.
    [JsonStringEnumMemberName("monthly")]
    Monthly = 1,       // Раз в месяц.
    [JsonStringEnumMemberName("quarterly")]
    Quarterly = 2,     // Раз в квартал.
    [JsonStringEnumMemberName("semiannual")]
    Semiannual = 3,    // Раз в полгода.
    [JsonStringEnumMemberName("annual")]
    Annual = 4,        // Раз в год.
    [JsonStringEnumMemberName("irregular")]
    Irregular = 5,     // Нерегулярные выплаты.
    [JsonStringEnumMemberName("every_two_months")]
    EveryTwoMonths = 6 // Раз в два месяца.
}
