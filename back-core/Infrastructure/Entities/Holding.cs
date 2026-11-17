namespace API.Infrastructure.Entities;

public class Holding : IEntity
{
    public int Id { get; set; }
    public int PortfolioId { get; set; }
    public required string BrokerInstrumentUid { get; set; }
    public required string Ticker { get; set; }
    public required string Name { get; set; }
    public short Type { get; set; }
    public required string Currency { get; set; }
    public decimal Quantity { get; set; }
    public decimal? AveragePurchasePrice { get; set; }
    public Portfolio Portfolio { get; set; } = null!;
    public ICollection<Operation> Operations { get; set; } = [];
}
