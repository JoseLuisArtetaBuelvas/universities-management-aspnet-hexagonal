using System.Text.Json.Serialization;

namespace UniversitiesManagement.Api.EntryPoints.Rest.V1.Dtos.Request;

/// <summary>
/// Datos de una universidad (Ejercicio 2). categoria: PUBLICA o PRIVADA. acceso: EXAMEN_ADMISION,
/// ICFES o INGRESO_DIRECTO. telefono: 10 dígitos. web: URL http(s).
/// </summary>
public sealed record UniversityRequest(
    [property: JsonPropertyName("nombre")] string? Name,
    [property: JsonPropertyName("categoria")] string? Category,
    [property: JsonPropertyName("web")] string? Website,
    [property: JsonPropertyName("rector")] string? Rector,
    [property: JsonPropertyName("email")] string? Email,
    [property: JsonPropertyName("acceso")] string? Access,
    [property: JsonPropertyName("telefono")] string? Phone,
    [property: JsonPropertyName("ciudad")] string? City,
    [property: JsonPropertyName("numeroCarreras")] int CareersCount,
    [property: JsonPropertyName("numSedes")] int CampusesCount);
