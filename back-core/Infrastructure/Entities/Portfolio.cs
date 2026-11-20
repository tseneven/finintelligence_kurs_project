using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Entities;

[Table("portfolios")]
public class Portfolio : IEntity
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Required]
    [Column("name")]
    public required string Name { get; set; }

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

    [Column("updated_at", TypeName = "timestamp with time zone")]
    public DateTimeOffset? UpdatedAt { get; set; }

    public User User { get; set; } = null!;
    public ICollection<PortfolioPosition> PortfolioPositions { get; set; } = [];
    public ICollection<Operation> Operations { get; set; } = [];
}
