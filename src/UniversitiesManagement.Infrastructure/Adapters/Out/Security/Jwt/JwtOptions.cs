namespace UniversitiesManagement.Infrastructure.Adapters.Out.Security.Jwt;

/// <summary>Configuración del JWT. El secreto llega por variable de entorno (JWT_SECRET), nunca del repositorio.</summary>
public sealed class JwtOptions
{
    public const int MinimumSecretBytes = 32; // HS256 exige al menos 256 bits

    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "universities-management-api";
    public string Audience { get; set; } = "universities-management-clients";
    public int ExpirationMinutes { get; set; } = 60;

    public void Validate()
    {
        if (System.Text.Encoding.UTF8.GetByteCount(Secret) < MinimumSecretBytes)
        {
            throw new InvalidOperationException(
                $"JWT_SECRET debe tener al menos {MinimumSecretBytes} bytes.");
        }
        if (ExpirationMinutes <= 0)
        {
            throw new InvalidOperationException("JWT_EXPIRATION_MINUTES debe ser mayor que cero.");
        }
    }
}
