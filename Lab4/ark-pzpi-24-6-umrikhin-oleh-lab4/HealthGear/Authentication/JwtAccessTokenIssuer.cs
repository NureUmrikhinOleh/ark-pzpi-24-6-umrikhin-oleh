using System.Globalization;
using System.Security.Claims;
using System.Text;
using HealthGear.Application.Common.Interfaces;
using HealthGear.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace HealthGear.Authentication;

/// <summary>
/// Видає підписані токени JWT із роллю, компанією та налаштуваннями локалізації користувача.
/// </summary>
public class JwtAccessTokenIssuer(IOptions<JwtOptions> options, TimeProvider timeProvider) : IAccessTokenIssuer
{
    private readonly JwtOptions _options = options.Value;

    public AccessToken Issue(User user)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var expiresAt = now.AddMinutes(_options.LifetimeMinutes);

        var claims = new List<Claim>
        {
            new(AppClaimTypes.UserId, user.Id.ToString(CultureInfo.InvariantCulture)),
            new(AppClaimTypes.Email, user.Email),
            new(AppClaimTypes.Name, user.FullName),
            new(AppClaimTypes.Role, user.Role.ToString()),
            new(AppClaimTypes.Language, user.Language),
            new(AppClaimTypes.UnitSystem, user.UnitSystem.ToString()),
            new(AppClaimTypes.TimeZone, user.TimeZone)
        };

        if (user.CompanyId is not null)
        {
            claims.Add(new Claim(AppClaimTypes.CompanyId, user.CompanyId.Value.ToString(CultureInfo.InvariantCulture)));
        }

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            Subject = new ClaimsIdentity(claims),
            NotBefore = now,
            IssuedAt = now,
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(CreateSigningKey(_options), SecurityAlgorithms.HmacSha256)
        };

        return new AccessToken(new JsonWebTokenHandler().CreateToken(descriptor), expiresAt);
    }

    public static SymmetricSecurityKey CreateSigningKey(JwtOptions options)
    {
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey));
    }
}
