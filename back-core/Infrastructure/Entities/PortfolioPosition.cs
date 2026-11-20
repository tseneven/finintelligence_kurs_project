using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Entities;

[Table("holdings")]
public class PortfolioPosition : IEntity
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("portfolio_id")]
    public int PortfolioId { get; set; }

    [Required]
    [Column("broker_instrument_uid")]
    public required string BrokerInstrumentUid { get; set; }

    [Required]
    [Column("ticker")]
    public required string Ticker { get; set; }

    [Required]
    [Column("name")]
    public required string Name { get; set; }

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

    public Portfolio Portfolio { get; set; } = null!;
    public ICollection<Operation> Operations { get; set; } = [];
}
