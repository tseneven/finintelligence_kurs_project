using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API.Infrastructure.Persistence.Entities;

[Table("portfolios")]
public class Portfolio : StandardEntity
{
    [Key]
    [Column("id")]
    public override int Id { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Required]
    [Column("name")]
    public required string Name { get; set; }

    [Required]
    [Column("broker_account_id")]
    public required string BrokerAccountId { get; set; }

    public User User { get; set; } = null!;
    public ICollection<PortfolioSnapshot> Snapshots { get; set; } = [];
    public ICollection<Operation> Operations { get; set; } = [];
}
