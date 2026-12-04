using UniversitiesManagement.Domain.ValueObjects;

namespace UniversitiesManagement.Domain.Ports.Out;

/// <summary>Convierte una contraseña en hash y la verifica. El dominio no sabe qué algoritmo se usa.</summary>
public interface IPasswordHasherPort
{
    PasswordHash Hash(PlainPassword password);
    bool Verify(string plainPassword, PasswordHash hash);
}
