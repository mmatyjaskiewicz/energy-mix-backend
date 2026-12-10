using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EnergyMix.Api.DTOs.Responses;
using EnergyMix.Api.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EnergyMix.Api.Services;

public class TokenService(IOptions<JwtSettings> options)
{
    private readonly JwtSettings settings = options.Value;

    public (string Token, DateTimeOffset ExpiresAt) GenerateToken(UserResponse user)
    {
        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(settings.ExpirationInMinutes);
        var claims = new List<Claim>
        {
            new("userId", user.Id.ToString()),
            new("username", user.Username)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(settings.Issuer, settings.Audience, claims, expires: expiresAt.UtcDateTime, signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
