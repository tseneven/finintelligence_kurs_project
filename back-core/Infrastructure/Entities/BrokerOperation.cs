namespace API.Infrastructure.Entities;

public enum OperationCategory { Unknown, Buy, Sell, Deposit, Withdrawal, Dividend, Coupon, Fee, Tax, Other }

public class BrokerOperation : IEntity
{
    public int Id { get; set; }
    public int BrokerageAccountId { get; set; }
    public int? InstrumentId { get; set; }
    public required string ProviderOperationId { get; set; }
    public string? ParentOperationId { get; set; }
    public string? Cursor { get; set; }
    public int ProviderType { get; set; }
    public int ProviderState { get; set; }
    public OperationCategory Category { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public required string Currency { get; set; }
    public decimal Payment { get; set; }
    public long Quantity { get; set; }
    public decimal? Price { get; set; }
    public string? PriceCurrency { get; set; }
    public decimal? Commission { get; set; }
    public string? CommissionCurrency { get; set; }
    public decimal? AccruedInterest { get; set; }
    public string? Description { get; set; }
    public string? RawPayload { get; set; }
    public DateTimeOffset SyncedAt { get; set; } = DateTimeOffset.UtcNow;
    public BrokerageAccount BrokerageAccount { get; set; } = null!;
    public Instrument? Instrument { get; set; }
}
