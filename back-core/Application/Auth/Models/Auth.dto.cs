using System.Text.Json.Serialization;

namespace API.Application.Auth.Models;

public class AuthDto
{
    [JsonPropertyName("user_id")] public String? UserId { get; set; }
    [JsonPropertyName("access_token")] public string? Token { get; set; }
    [JsonPropertyName("refresh_token")] public string? RefreshToken { get; set; }
    [JsonPropertyName("result")] public LoginResult LoginResult { get; set; }
}
