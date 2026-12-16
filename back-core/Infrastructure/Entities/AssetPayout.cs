using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Entities;

[Table("asset_payouts")]
public class AssetPayout : StandardEntity
{
    [Column("id")]
    public override int Id { get; set; }

    [Column("asset_instrument_id")]
    public int AssetInstrumentId { get; set; }

    [Column("type")]
    public AssetPayoutType Type { get; set; }

    [Column("amount"), Precision(28, 9)]
    public decimal Amount { get; set; }

    [Column("currency"), MaxLength(3)]
    public required string Currency { get; set; }

    [Column("percentage"), Precision(18, 8)]
    public decimal? Percentage { get; set; }

    [Column("payment_date")]
    public DateOnly? PaymentDate { get; set; }

    public AssetInstrument AssetInstrument { get; set; } = null!;
}

public enum AssetPayoutType : short
{
    Dividend = 1,
    Coupon = 2
}
