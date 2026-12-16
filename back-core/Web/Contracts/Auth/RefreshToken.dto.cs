using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace API.Web.Contracts.Auth;

public sealed class RefreshTokenRequest
{
    [Required]
    [JsonPropertyName("refresh_token")]
    public required string RefreshToken { get; init; }
}
