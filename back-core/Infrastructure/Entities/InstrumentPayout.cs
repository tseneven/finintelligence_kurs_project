namespace API.Infrastructure.Entities;

public enum PayoutKind { Dividend = 1, Coupon = 2 }
public enum PayoutStatus { Announced = 1, Forecast = 2, Cancelled = 3 }

public class InstrumentPayout : IEntity
{
    public int Id { get; set; }
    public int InstrumentId { get; set; }
    public required string SourceKey { get; set; }
    public PayoutKind Kind { get; set; }
    public PayoutStatus Status { get; set; } = PayoutStatus.Announced;
    public decimal? AmountPerUnit { get; set; }
    public string? Currency { get; set; }
    public DateTimeOffset? PaymentDate { get; set; }
    public DateTimeOffset? RecordDate { get; set; }
    public DateTimeOffset? LastBuyDate { get; set; }
    public DateTimeOffset? DeclaredDate { get; set; }
    public DateTimeOffset? PeriodStart { get; set; }
    public DateTimeOffset? PeriodEnd { get; set; }
    public long? CouponNumber { get; set; }
    public int? ProviderCouponType { get; set; }
    public string? ProviderDividendType { get; set; }
    public string? RawPayload { get; set; }
    public DateTimeOffset SyncedAt { get; set; } = DateTimeOffset.UtcNow;
    public Instrument Instrument { get; set; } = null!;
}
