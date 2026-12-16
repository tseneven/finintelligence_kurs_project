using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Persistence.Entities;

[Table("holdings")]
public class Holdings : StandardEntity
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

[JsonConverter(typeof(JsonStringEnumConverter<PortfolioPositionType>))]
public enum PortfolioPositionType : short
{
    [JsonStringEnumMemberName("unknown")]
    Unknown = 0,
    [JsonStringEnumMemberName("share")]
    Share = 1,
    [JsonStringEnumMemberName("bond")]
    Bond = 2,
    [JsonStringEnumMemberName("etf")]
    Etf = 3,
    [JsonStringEnumMemberName("currency")]
    Currency = 4,
    [JsonStringEnumMemberName("futures")]
    Futures = 5,
    [JsonStringEnumMemberName("option")]
    Option = 6
}

// todo нам бы сделать словарь активов
