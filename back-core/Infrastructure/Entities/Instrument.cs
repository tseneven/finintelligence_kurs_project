namespace API.Infrastructure.Entities;

public enum InstrumentKind { Unspecified, Bond, Share, Currency, Etf, Futures, StructuredProduct, Option, ClearingCertificate, Index, Commodity }
public enum PriceUnit { Currency = 1, PercentOfNominal = 2, Points = 3 }

public class Instrument : IEntity
{
    public int Id { get; set; }
    public required string ProviderUid { get; set; }
    public string? PositionUid { get; set; }
    public string? AssetUid { get; set; }
    public string? Figi { get; set; }
    public string? Isin { get; set; }
    public required string Ticker { get; set; }
    public string ClassCode { get; set; } = "";
    public required string Name { get; set; }
    public InstrumentKind Kind { get; set; }
    public string? Currency { get; set; }
    public int? LotSize { get; set; }
    public decimal? Nominal { get; set; }
    public string? NominalCurrency { get; set; }
    public PriceUnit PriceUnit { get; set; } = PriceUnit.Currency;
    public bool IsMetadataComplete { get; set; }
    public DateTimeOffset SyncedAt { get; set; } = DateTimeOffset.UtcNow;
}
