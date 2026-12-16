using System.Text.Json.Serialization;

namespace API.Web.Contracts.Portfolio;

public class SaveTInvestAccountsRequest : GetTInvestAccountRequest
{
    [JsonPropertyName("tinvest_broker_accounts_id")] public required string[] BrokerAccountsId { get; set; }
}