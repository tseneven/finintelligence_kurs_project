using System.Text.Json.Serialization;

namespace API.Application.DTO.Auth;

public class LoginDTO
{
    
    [JsonPropertyName("email")]
    public required string Email { get; set; }

    [JsonPropertyName("password")]
    public required string Password { get; set; }
}
