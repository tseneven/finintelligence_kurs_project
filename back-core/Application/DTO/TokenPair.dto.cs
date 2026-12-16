using System.Text.Json.Serialization;

namespace API.Application.DTO;

public sealed class TokenPair
{
    [JsonPropertyName("token")] public required string Token { get; init; }
    [JsonPropertyName("refresh_token")] public required string RefreshToken { get; init; }
}