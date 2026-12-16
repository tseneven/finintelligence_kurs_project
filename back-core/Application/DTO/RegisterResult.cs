using System.Text.Json.Serialization;

namespace API.Application.DTO;

public enum RegisterResult
{
    [JsonStringEnumMemberName("error")]
    Error,
    [JsonStringEnumMemberName("success")]
    Success ,
    [JsonStringEnumMemberName("already_exists")]
    AlreadyExists
}
