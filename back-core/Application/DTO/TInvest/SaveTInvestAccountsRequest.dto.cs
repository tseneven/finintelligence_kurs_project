using System.Text.Json.Serialization;

namespace API.Application.DTO.TInvest;

public class SaveTInvestAccountsRequest : GetTInvestAccountRequest
{
    [JsonPropertyName("tinvest_broker_accounts_id")] public required string[] BrokerAccountsId { get; set; }
}