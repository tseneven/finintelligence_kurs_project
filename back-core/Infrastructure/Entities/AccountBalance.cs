namespace API.Infrastructure.Entities;

public class AccountBalance : IEntity
{
    public int Id { get; set; }
    public int BrokerageAccountId { get; set; }
    public required string Currency { get; set; }
    public decimal Amount { get; set; }
    public decimal BlockedAmount { get; set; }
    public DateTimeOffset SyncedAt { get; set; } = DateTimeOffset.UtcNow;
    public BrokerageAccount BrokerageAccount { get; set; } = null!;
}
