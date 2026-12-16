using System.Text.Json.Serialization;

namespace API.Application.DTO.TInvest;

public class TInvestPortfolioRequest
{
    // ID счёта для запроса портфеля.
    [JsonPropertyName("accountId")] public required string AccountId { get; set; }
}
