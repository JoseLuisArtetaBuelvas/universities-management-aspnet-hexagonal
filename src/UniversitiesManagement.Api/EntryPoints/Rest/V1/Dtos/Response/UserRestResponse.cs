using System.Text.Json.Serialization;

namespace UniversitiesManagement.Api.EntryPoints.Rest.V1.Dtos.Response;

/// <summary>Usuario sin contraseña.</summary>
public sealed record UserRestResponse(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("nombre")] string Name,
    [property: JsonPropertyName("email")] string Email,
    [property: JsonPropertyName("rol")] string Role,
    [property: JsonPropertyName("estado")] string Status,
    [property: JsonPropertyName("creadoEn")] DateTime CreatedAt,
    [property: JsonPropertyName("actualizadoEn")] DateTime UpdatedAt);

/// <summary>Token JWT y datos del usuario que inició sesión.</summary>
public sealed record LoginRestResponse(
    [property: JsonPropertyName("accessToken")] string AccessToken,
    [property: JsonPropertyName("tokenType")] string TokenType,
    [property: JsonPropertyName("expiraEn")] DateTime ExpiresAt,
    [property: JsonPropertyName("usuario")] UserRestResponse User);
