using System.Text.Json.Serialization;

namespace UniversitiesManagement.Api.EntryPoints.Rest.V1.Dtos.Response;

/// <summary>Universidad tal como la entrega la API.</summary>
public sealed record UniversityRestResponse(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("nombre")] string Name,
    [property: JsonPropertyName("categoria")] string Category,
    [property: JsonPropertyName("web")] string Website,
    [property: JsonPropertyName("rector")] string Rector,
    [property: JsonPropertyName("email")] string Email,
    [property: JsonPropertyName("acceso")] string Access,
    [property: JsonPropertyName("telefono")] string Phone,
    [property: JsonPropertyName("ciudad")] string City,
    [property: JsonPropertyName("numeroCarreras")] int CareersCount,
    [property: JsonPropertyName("numSedes")] int CampusesCount,
    [property: JsonPropertyName("creadoPor")] Guid? CreatedBy,
    [property: JsonPropertyName("creadoEn")] DateTime CreatedAt,
    [property: JsonPropertyName("actualizadoEn")] DateTime UpdatedAt);
