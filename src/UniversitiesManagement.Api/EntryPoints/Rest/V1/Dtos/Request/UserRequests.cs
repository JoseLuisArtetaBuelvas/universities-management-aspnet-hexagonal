using System.Text.Json.Serialization;

namespace UniversitiesManagement.Api.EntryPoints.Rest.V1.Dtos.Request;

/// <summary>Creación de usuario por un ADMIN. rol: ADMIN, MEMBER o REVIEWER.</summary>
public sealed record CreateUserRequest(
    [property: JsonPropertyName("nombre")] string? Name,
    [property: JsonPropertyName("email")] string? Email,
    [property: JsonPropertyName("clave")] string? Password,
    [property: JsonPropertyName("rol")] string? Role);

/// <summary>
/// Actualización de usuario. clave, rol y estado son opcionales; rol y estado solo los cambia un
/// ADMIN sobre otra cuenta. estado: ACTIVE, INACTIVE o BLOCKED.
/// </summary>
public sealed record UpdateUserRequest(
    [property: JsonPropertyName("nombre")] string? Name,
    [property: JsonPropertyName("email")] string? Email,
    [property: JsonPropertyName("clave")] string? Password,
    [property: JsonPropertyName("rol")] string? Role,
    [property: JsonPropertyName("estado")] string? Status);
