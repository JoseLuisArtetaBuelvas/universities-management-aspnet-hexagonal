using UniversitiesManagement.Application.Dtos.Request;

namespace UniversitiesManagement.Application.Dtos.Commands;

/// <summary>Registrar una universidad.</summary>
public sealed record CreateUniversityCommand(UniversityDataRequest Data);

/// <summary>Reemplazar los datos de una universidad existente.</summary>
public sealed record UpdateUniversityCommand(Guid Id, UniversityDataRequest Data);

/// <summary>Eliminar una universidad.</summary>
public sealed record DeleteUniversityCommand(Guid Id);
