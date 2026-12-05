using System.Text.Json.Serialization;

namespace UniversitiesManagement.Api.EntryPoints.Rest.V1.Dtos.Request;

/// <summary>Credenciales para iniciar sesión.</summary>
public sealed record LoginRequest(
    [property: JsonPropertyName("email")] string? Email,
    [property: JsonPropertyName("clave")] string? Password);

/// <summary>Registro público. La cuenta se crea con rol MEMBER.</summary>
public sealed record RegisterUserRequest(
    [property: JsonPropertyName("nombre")] string? Name,
    [property: JsonPropertyName("email")] string? Email,
    [property: JsonPropertyName("clave")] string? Password);
