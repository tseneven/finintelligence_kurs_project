using System.Text.Json.Serialization;
using API.Application.DTO;
using API.Domain;
using API.Infrastructure.DependencyInjection;
using API.Infrastructure.Entities;
using API.Infrastructure.Helpers;
using API.Infrastructure.Services.Auth;
using Microsoft.EntityFrameworkCore;

namespace API.Application.Services.Auth
{
    public class AuthService(RefreshTokenService refreshTokens, EntityStorage entityStorage) : IScopedDependency
    {
        public async Task<RegisterResult> Register(RegisterDto registerDto)
        {
            try
            {
                var result = entityStorage.Select<User>().FirstOrDefault(u => u.Email == registerDto.Email);

                if (result == null)
                {
                    var salt = PasswordHelper.GenerateSalt();
                    var saltString = Convert.ToBase64String(salt);
                    var hashPassword = PasswordHelper.HashPassword(registerDto.Password, salt);
                    var hashPasswordString = Convert.ToBase64String(hashPassword);
                    User userDto = new User()
                    {
                        Email = registerDto.Email,
                        Salt = saltString,
                        HashPassword = hashPasswordString,
                    };

                    await entityStorage.CreateAsync(userDto);
                    return RegisterResult.Success;
                }

                return RegisterResult.AlreadyExists;
            }
            catch (Exception ex)
            {
                Logger.Error("Что-то пошло не так..", ex);
                return RegisterResult.Error;
            }
        }

        public async Task<AuthDto> LoginAsync(LoginDTO loginReq)
        {
            try
            {
                var userEntity = await entityStorage.Select<User>()
                    .FirstOrDefaultAsync(u => u.Email == loginReq.Email);

                if (userEntity == null)
                    return new AuthDto { LoginResult = LoginResult.NotFound };

                var userDto = new UserDTO
                {
                    Id = userEntity.Id,
                    Email = userEntity.Email,
                    PasswordHash = userEntity.HashPassword,
                    Salt = userEntity.Salt,
                };

                var saltBytes = Convert.FromBase64String(userDto.Salt);
                var hashPassword = PasswordHelper.HashPassword(loginReq.Password, saltBytes);
                var hashPasswordString = Convert.ToBase64String(hashPassword);

                if (userDto.PasswordHash == hashPasswordString)
                {
                    var tokens = await refreshTokens.IssueAsync(userEntity);
                    return new AuthDto
                    {
                        Token = tokens.Token,
                        RefreshToken = tokens.RefreshToken,
                        UserId = userEntity.Id.ToString(),
                        LoginResult = LoginResult.Success
                    };
                }

                return new AuthDto { LoginResult = LoginResult.InvalidPassword };
            }
            catch (Exception ex)
            {
                Logger.Error($"{loginReq.Email}: Что-то упало...", ex);
                return new AuthDto { LoginResult = LoginResult.Unknown };
            }
        }
    }

    public class AuthDto
    {
        [JsonPropertyName("user_id")] public String? UserId { get; set; }
        [JsonPropertyName("access_token")] public string? Token { get; set; }

        [JsonPropertyName("refresh_token")] public string? RefreshToken { get; set; }
        [JsonPropertyName("result")] public LoginResult LoginResult { get; set; }
    }

    public enum RegisterResult
    {
        [JsonStringEnumMemberName("error")] 
        Error,
        [JsonStringEnumMemberName("success")] 
        Success ,
        [JsonStringEnumMemberName("already_exists")] 
        AlreadyExists
    }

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
}
