using System.Text.Json.Serialization;

namespace API.Application.DTO.TInvest;

public class GetTInvestAccountRequest()
{
    // todo похорошему ассимитрично шифровать токен
    [JsonPropertyName("tinvest_access_token")] public required string Token { get; set; }
}
