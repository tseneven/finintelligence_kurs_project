namespace API.Infrastructure.Entities;

public class InstrumentCandle : IEntity
{
    public int Id { get; set; }
    public int InstrumentId { get; set; }
    public int Interval { get; set; }
    public int Source { get; set; }
    public DateTimeOffset OpenTime { get; set; }
    public decimal Open { get; set; }
    public decimal High { get; set; }
    public decimal Low { get; set; }
    public decimal Close { get; set; }
    public PriceUnit PriceUnit { get; set; } = PriceUnit.Currency;
    public long VolumeLots { get; set; }
    public bool IsComplete { get; set; }
    public DateTimeOffset SyncedAt { get; set; } = DateTimeOffset.UtcNow;
    public Instrument Instrument { get; set; } = null!;
}
