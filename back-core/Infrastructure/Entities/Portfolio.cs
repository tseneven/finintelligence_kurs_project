namespace API.Infrastructure.Entities;

public class Portfolio : IEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public required string Name { get; set; }
    public required string BrokerAccountId { get; set; }
    public required string Currency { get; set; }
    public decimal CashBalance { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public User User { get; set; } = null!;
    public ICollection<Holding> Holdings { get; set; } = [];
    public ICollection<Operation> Operations { get; set; } = [];
}
