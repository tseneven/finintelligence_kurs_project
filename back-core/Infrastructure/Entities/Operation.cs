namespace API.Infrastructure.Entities;

public class Operation
{
    public long Id { get; set; }
    public int PortfolioId { get; set; }
    public int? HoldingId { get; set; }
    public required string BrokerOperationId { get; set; }
    public short Type { get; set; }
    public short State { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public long? Quantity { get; set; }
    public decimal Amount { get; set; }
    public required string Currency { get; set; }
    public decimal? Price { get; set; }
    public decimal? Commission { get; set; }
    public string? CommissionCurrency { get; set; }
    public Portfolio Portfolio { get; set; } = null!;
    public Holding? Holding { get; set; }
}
