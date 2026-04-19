using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;

namespace BaashaAI.Infrastructure.Services;

public class JwtService(IConfiguration configuration, IRedisConnectionFactory redis) : IJwtService
{
    private readonly string _secretKey = configuration["JwtSettings:SecretKey"]
        ?? throw new InvalidOperationException("JWT SecretKey not configured.");
    private readonly string _issuer = configuration["JwtSettings:Issuer"] ?? "BaashaAI";
    private readonly string _audience = configuration["JwtSettings:Audience"] ?? "BaashaAI.Client";
    private readonly int _accessTokenExpiryMinutes = int.Parse(configuration["JwtSettings:AccessTokenExpiryMinutes"] ?? "60");
    private readonly int _refreshTokenExpiryDays = int.Parse(configuration["JwtSettings:RefreshTokenExpiryDays"] ?? "7");
    private const string RefreshTokenPrefix = "refresh_token:";
    private const string UserTokensPrefix = "user_tokens:";

    public string GenerateAccessToken(User user)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("firstName", user.FirstName),
            new("lastName", user.LastName),
            new(ClaimTypes.Role, user.Role.ToString()),
        };

        if (user.TenantId.HasValue)
            claims.Add(new Claim("tenantId", user.TenantId.Value.ToString()));

        foreach (var permission in user.GetPermissions())
            claims.Add(new Claim("permission", permission));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_accessTokenExpiryMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<string> GenerateRefreshTokenAsync(Guid userId)
    {
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var db = redis.GetDatabase();
        var expiry = TimeSpan.FromDays(_refreshTokenExpiryDays);

        await db.StringSetAsync($"{RefreshTokenPrefix}{token}", userId.ToString(), expiry);
        await db.SetAddAsync($"{UserTokensPrefix}{userId}", token);
        await db.KeyExpireAsync($"{UserTokensPrefix}{userId}", expiry);

        return token;
    }

    public async Task<Guid?> ValidateRefreshTokenAsync(string refreshToken)
    {
        var db = redis.GetDatabase();
        var value = await db.StringGetAsync($"{RefreshTokenPrefix}{refreshToken}");
        return value.HasValue && Guid.TryParse(value, out var userId) ? userId : null;
    }

    public async Task RevokeRefreshTokenAsync(string refreshToken)
    {
        var db = redis.GetDatabase();
        var value = await db.StringGetAsync($"{RefreshTokenPrefix}{refreshToken}");
        if (value.HasValue)
        {
            await db.KeyDeleteAsync($"{RefreshTokenPrefix}{refreshToken}");
            if (Guid.TryParse(value, out var userId))
                await db.SetRemoveAsync($"{UserTokensPrefix}{userId}", refreshToken);
        }
    }

    public async Task RevokeAllUserTokensAsync(Guid userId)
    {
        var db = redis.GetDatabase();
        var tokens = await db.SetMembersAsync($"{UserTokensPrefix}{userId}");
        var tasks = tokens.Select(t => db.KeyDeleteAsync($"{RefreshTokenPrefix}{t}"));
        await Task.WhenAll(tasks);
        await db.KeyDeleteAsync($"{UserTokensPrefix}{userId}");
    }
}
