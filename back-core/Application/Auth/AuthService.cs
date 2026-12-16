using API.Application.Auth.Models;
using API.Infrastructure.Security;
using API.Infrastructure.DependencyInjection;
using API.Infrastructure.Persistence.Entities;
using API.Infrastructure.Logging;
using API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace API.Application.Auth
{
    public class AuthService(RefreshTokenService refreshTokens, EntityStorage entityStorage) : IScopedDependency
    {
        public async Task<RegisterResult> Register(string email, string password)
        {
            try
            {
                var result = entityStorage.Select<User>().FirstOrDefault(u => u.Email == email);

                if (result == null)
                {
                    var salt = PasswordHelper.GenerateSalt();
                    var saltString = Convert.ToBase64String(salt);
                    var hashPassword = PasswordHelper.HashPassword(password, salt);
                    var hashPasswordString = Convert.ToBase64String(hashPassword);
                    User userDto = new User()
                    {
                        Email = email,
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

        public async Task<AuthDto> LoginAsync(string email, string password)
        {
            try
            {
                var userEntity = await entityStorage.Select<User>()
                    .FirstOrDefaultAsync(u => u.Email == email);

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
                var hashPassword = PasswordHelper.HashPassword(password, saltBytes);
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
                Logger.Error($"{email}: Что-то упало...", ex);
                return new AuthDto { LoginResult = LoginResult.Unknown };
            }
        }
    }
}
