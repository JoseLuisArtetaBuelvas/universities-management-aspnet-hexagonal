namespace UniversitiesManagement.Application.Dtos.Queries;

/// <summary>Consultar una universidad por id.</summary>
public sealed record GetUniversityByIdQuery(Guid Id);

/// <summary>Listar universidades, opcionalmente filtradas por ciudad y categoría.</summary>
public sealed record ListUniversitiesQuery(string? City = null, string? Category = null);
