using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Persistence.Entities;

[Table("portfolio_snapshots")]
public class PortfolioSnapshot : StandardEntity
{
    [Key]
    [Column("id")]
    public override int Id { get; set; }

    [Column("portfolio_id")]
    public int PortfolioId { get; set; }

    [Required]
    [Column("broker_account_id")]
    public required string BrokerAccountId { get; set; }

    [Required]
    [MaxLength(3)]
    [Column("currency")]
    public required string Currency { get; set; }

    [Precision(28, 9)]
    [Column("cash_balance")]
    public decimal CashBalance { get; set; }

    public Portfolio Portfolio { get; set; } = null!;
    public ICollection<Holdings> Positions { get; set; } = [];
}
