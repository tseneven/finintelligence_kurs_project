using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Entities;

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

    [Column("payment_dates", TypeName = "date[]")]
    public DateOnly[] PaymentDates { get; set; } = [];

    public AssetInstrument AssetInstrument { get; set; } = null!;
}
