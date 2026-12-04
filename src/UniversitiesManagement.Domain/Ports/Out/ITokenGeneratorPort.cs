using UniversitiesManagement.Domain.Models;

namespace UniversitiesManagement.Domain.Ports.Out;

/// <summary>Token de acceso emitido tras un inicio de sesión válido.</summary>
public sealed record AccessToken(string Value, DateTime ExpiresAt);

/// <summary>Emite el token de acceso (JWT) de un usuario.</summary>
public interface ITokenGeneratorPort
{
    AccessToken Generate(User user);
}
