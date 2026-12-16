using System.Text.Json.Serialization;

namespace API.Application.Auth.Models;

[JsonConverter(typeof(JsonStringEnumConverter<LoginResult>))]
public enum LoginResult
{
    [JsonStringEnumMemberName("unknown")]
    Unknown,
    [JsonStringEnumMemberName("success")]
    Success,
    [JsonStringEnumMemberName("not_found")]
    NotFound,
    [JsonStringEnumMemberName("invalid_password")]
    InvalidPassword
}
