namespace API.Infrastructure.Entities;

public class InstrumentQuote : IEntity
{
    public int Id { get; set; }
    public int InstrumentId { get; set; }
    public int ProviderPriceType { get; set; }
    public decimal Price { get; set; }
    public PriceUnit PriceUnit { get; set; } = PriceUnit.Currency;
    public decimal? CurrencyPrice { get; set; }
    public string? Currency { get; set; }
    public decimal? PreviousClosePrice { get; set; }
    public DateTimeOffset PriceAt { get; set; }
    public DateTimeOffset ReceivedAt { get; set; } = DateTimeOffset.UtcNow;
    public Instrument Instrument { get; set; } = null!;
}
