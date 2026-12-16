using System.Security.Cryptography;
using System.Text;
using API.Application.Auth.Models;
using API.Infrastructure.Security;
using API.Infrastructure.DependencyInjection;
using API.Infrastructure.Persistence.Entities;
using API.Infrastructure.Logging;
using API.Infrastructure.Persistence;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace API.Application.Auth;

public class RefreshTokenService(EntityStorage entityStorage, JwtService jwtService) : IScopedDependency
{
    public async Task<TokenPair> IssueAsync(User user)
    {
        var jti = Guid.NewGuid();
        var access = jwtService.GenerateToken(user.Id.ToString(), user.Email, jti);
        var refresh = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var stored = new RefreshToken
        {
            TokenHash = Hash(refresh),
            UserId = user.Id,
            AccessTokenId = jti,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(7)
        };

        await entityStorage.CreateEntityAsync(stored);
        return new TokenPair
        {
            Token = access,
            RefreshToken = refresh
        };
    }

    public async Task<TokenPair?> RotateAsync(string token)
    {
        var hash = Hash(token);
        var revokedTokens = entityStorage.Select<RevokedToken>();
        var stored = await entityStorage.Select<RefreshToken>()
            .Include(x => x.User)
            .SingleOrDefaultAsync(x => x.TokenHash == hash && x.ExpiresAt > DateTimeOffset.UtcNow
                && !revokedTokens.Any(revoked => revoked.Jti == x.AccessTokenId));
        if (stored is null)
            return null;

        var user = stored.User;
        await entityStorage.DeleteAsync(stored);
        return await IssueAsync(user);
    }

    public async Task<bool> LogoutAsync(
        string token,
        int userId,
        Guid jti,
        DateTimeOffset expiresAt)
    {
        var hash = Hash(token);
        var stored = await entityStorage.Select<RefreshToken>()
            .SingleOrDefaultAsync(x => x.TokenHash == hash && x.UserId == userId
                && x.AccessTokenId == jti && x.ExpiresAt > DateTimeOffset.UtcNow);
        if (stored is null)
            return false;

        var revoked = new RevokedToken { Jti = jti, ExpiresAt = expiresAt };
        await entityStorage.CreateEntityAsync(revoked);
        await entityStorage.DeleteAsync(stored);
        return true;
    }

    public Task<bool> IsAccessTokenRevokedAsync(Guid jti)
    {
        var minimumExpiry = DateTimeOffset.UtcNow - TokenValidationParameters.DefaultClockSkew;
        return entityStorage.Select<RevokedToken>()
            .AnyAsync(x => x.Jti == jti && x.ExpiresAt >= minimumExpiry);
    }

    private static string Hash(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
