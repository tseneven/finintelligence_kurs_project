using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace API.Application.DTO;

public sealed record RefreshTokenRequest([Required] [property: JsonPropertyName("refresh_token")] string RefreshToken);

public sealed record TokenPair(string Token, [property: JsonPropertyName("refresh_token")] string RefreshToken);
