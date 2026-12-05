using System.Text.Json.Serialization;

namespace UniversitiesManagement.Api.EntryPoints.Rest.Errors;

/// <summary>Formato único de error de la API.</summary>
public sealed record ApiErrorResponse(
    [property: JsonPropertyName("status")] int Status,
    [property: JsonPropertyName("error")] string Error,
    [property: JsonPropertyName("mensaje")] string Message,
    [property: JsonPropertyName("campo")] string? Field,
    [property: JsonPropertyName("ruta")] string Path,
    [property: JsonPropertyName("fecha")] DateTime Timestamp);
