using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Ports.Out;

namespace UniversitiesManagement.Infrastructure.Adapters.Out.Security.Jwt;

/// <summary>Emite un JWT firmado con HMAC-SHA256 que lleva id, correo, nombre y rol del usuario.</summary>
public sealed class JwtTokenGeneratorAdapter(IOptions<JwtOptions> options, IClockPort clock) : ITokenGeneratorPort
{
    private readonly JwtOptions _options = options.Value;

    public AccessToken Generate(User user)
    {
        var now = clock.UtcNow;
        var expiresAt = now.AddMinutes(_options.ExpirationMinutes);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secret));

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtClaimNames.Subject, user.Id.ToString()),
                new Claim(JwtClaimNames.Email, user.Email.Value),
                new Claim(JwtClaimNames.Name, user.Name.Value),
                new Claim(JwtClaimNames.Role, user.Role.ToString()),
            ]),
        };

        return new AccessToken(new JsonWebTokenHandler().CreateToken(descriptor), expiresAt);
    }
}
