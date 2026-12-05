using UniversitiesManagement.Domain.Enums;

namespace UniversitiesManagement.Domain.Ports.Out;

/// <summary>Filtros opcionales del listado de universidades.</summary>
public sealed record UniversityFilter(string? City = null, UniversityCategory? Category = null);
