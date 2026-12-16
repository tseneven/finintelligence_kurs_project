using System.Text.Json.Serialization;

namespace API.Application.DTO.TInvest;

public sealed class TInvestBondCouponsResponse
{
    // Купонные выплаты за запрошенный период.
    [JsonPropertyName("events")] public TInvestBondCoupon[] Events { get; init; } = [];
}
