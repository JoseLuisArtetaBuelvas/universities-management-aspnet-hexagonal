using UniversitiesManagement.Domain.Ports.Out;
using UniversitiesManagement.Domain.ValueObjects;

namespace UniversitiesManagement.Infrastructure.Adapters.Out.Security;

/// <summary>Implementa el puerto de hash con BCrypt (factor de costo 12, sal aleatoria incluida en el hash).</summary>
public sealed class BCryptPasswordHasherAdapter : IPasswordHasherPort
{
    private const int WorkFactor = 12;

    public PasswordHash Hash(PlainPassword password) =>
        new(BCrypt.Net.BCrypt.HashPassword(password.Value, WorkFactor));

    public bool Verify(string plainPassword, PasswordHash hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(plainPassword, hash.Value);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return false; // un hash corrupto en la base de datos nunca autentica
        }
    }
}
