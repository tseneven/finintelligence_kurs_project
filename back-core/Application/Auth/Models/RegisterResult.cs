using System.Text.Json.Serialization;

namespace API.Application.Auth.Models;

[JsonConverter(typeof(JsonStringEnumConverter<RegisterResult>))]
public enum RegisterResult
{
    [JsonStringEnumMemberName("error")]
    Error,
    [JsonStringEnumMemberName("success")]
    Success,
    [JsonStringEnumMemberName("already_exists")]
    AlreadyExists
}
