using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Entities;

[Table("holdings")]
public class PortfolioPosition : StandardEntity
{
    [Key]
    [Column("id")]
    public override int Id { get; set; }

    [Column("snapshot_id")]
    public int SnapshotId { get; set; }

    [Required]
    [Column("broker_instrument_uid")]
    public required string BrokerInstrumentUid { get; set; }

    [Required]
    [Column("ticker")]
    public required string Ticker { get; set; }

    [Column("name")]
    public string? Name { get; set; }

    [Column("type")]
    public short Type { get; set; }

    [Required]
    [MaxLength(3)]
    [Column("currency")]
    public required string Currency { get; set; }

    [Precision(28, 9)]
    [Column("quantity")]
    public decimal Quantity { get; set; }

    [Precision(28, 9)]
    [Column("average_purchase_price")]
    public decimal? AveragePurchasePrice { get; set; }

    public PortfolioSnapshot Snapshot { get; set; } = null!;
}

public enum PortfolioPositionType : short
{
    Unknown = 0,
    Share = 1,
    Bond = 2,
    Etf = 3,
    Currency = 4,
    Futures = 5,
    Option = 6
}

// todo нам бы сделать словарь активов