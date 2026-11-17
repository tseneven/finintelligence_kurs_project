namespace API.Infrastructure.Entities;

public class PortfolioSnapshot : IEntity
{
    public int Id { get; set; }
    public int BrokerageAccountId { get; set; }
    public DateTimeOffset CapturedAt { get; set; }
    public required string BaseCurrency { get; set; }
    public decimal TotalValue { get; set; }
    public decimal? CashValue { get; set; }
    public decimal? ProviderExpectedYieldPercent { get; set; }
    public BrokerageAccount BrokerageAccount { get; set; } = null!;
}
