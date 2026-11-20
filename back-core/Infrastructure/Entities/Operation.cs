using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Entities;

[Table("operations")]
public class Operation
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("portfolio_id")]
    public int PortfolioId { get; set; }

    [Column("holding_id")]
    public int? HoldingId { get; set; }

    [Required]
    [Column("broker_operation_id")]
    public required string BrokerOperationId { get; set; }

    [Column("type")]
    public short Type { get; set; }

    [Column("state")]
    public short State { get; set; }

    [Column("occurred_at", TypeName = "timestamp with time zone")]
    public DateTimeOffset OccurredAt { get; set; }

    [Column("quantity")]
    public long? Quantity { get; set; }

    [Precision(28, 9)]
    [Column("amount")]
    public decimal Amount { get; set; }

    [Required]
    [MaxLength(3)]
    [Column("currency")]
    public required string Currency { get; set; }

    [Precision(28, 9)]
    [Column("price")]
    public decimal? Price { get; set; }

    [Precision(28, 9)]
    [Column("commission")]
    public decimal? Commission { get; set; }

    [MaxLength(3)]
    [Column("commission_currency")]
    public string? CommissionCurrency { get; set; }

    public Portfolio Portfolio { get; set; } = null!;
    public PortfolioPosition? Holding { get; set; }
}
