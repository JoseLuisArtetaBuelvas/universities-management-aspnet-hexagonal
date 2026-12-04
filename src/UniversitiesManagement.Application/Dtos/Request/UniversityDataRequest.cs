namespace UniversitiesManagement.Application.Dtos.Request;

/// <summary>
/// Atributos de una universidad tal como llegan a la aplicación (texto y números sin validar).
/// Los value objects del dominio los validan al mapearlos.
/// </summary>
public sealed record UniversityDataRequest(
    string? Name,
    string? Category,
    string? Website,
    string? Rector,
    string? Email,
    string? Access,
    string? Phone,
    string? City,
    int CareersCount,
    int CampusesCount);
