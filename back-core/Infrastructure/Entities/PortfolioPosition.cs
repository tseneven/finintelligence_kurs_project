namespace API.Infrastructure.Entities;

public class PortfolioPosition : IEntity
{
    public int Id { get; set; }
    public int BrokerageAccountId { get; set; }
    public int InstrumentId { get; set; }
    public string? ProviderPositionUid { get; set; }
    public decimal Quantity { get; set; }
    public decimal? AveragePrice { get; set; }
    public decimal? AveragePriceFifo { get; set; }
    public decimal? CurrentPrice { get; set; }
    public string? PriceCurrency { get; set; }
    public decimal? CurrentNkd { get; set; }
    public bool IsBlocked { get; set; }
    public DateTimeOffset SyncedAt { get; set; } = DateTimeOffset.UtcNow;
    public BrokerageAccount BrokerageAccount { get; set; } = null!;
    public Instrument Instrument { get; set; } = null!;
}
