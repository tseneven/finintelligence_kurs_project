namespace API.Infrastructure.Entities;

public class AccountSyncState : IEntity
{
    public int Id { get; set; }
    public int BrokerageAccountId { get; set; }
    public DateTimeOffset? PortfolioSyncedAt { get; set; }
    public DateTimeOffset? OperationsSyncedAt { get; set; }
    public DateTimeOffset? OperationsWindowFrom { get; set; }
    public DateTimeOffset? OperationsWindowTo { get; set; }
    public string? NextOperationsCursor { get; set; }
    public BrokerageAccount BrokerageAccount { get; set; } = null!;
}
