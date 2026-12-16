using System.Text.Json.Serialization;

namespace API.Infrastructure.Integrations.TBank.Contracts;

public sealed class TInvestBondCouponsResponse
{
    // Купонные выплаты за запрошенный период.
    [JsonPropertyName("events")] public TInvestBondCoupon[] Events { get; init; } = [];
}
