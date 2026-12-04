using UniversitiesManagement.Application.Dtos.Commands;
using UniversitiesManagement.Application.Dtos.Queries;
using UniversitiesManagement.Application.Dtos.Response;
using UniversitiesManagement.Domain.Models;

namespace UniversitiesManagement.Application.Ports.In;

/// <summary>Puertos de entrada de universidades. Cada uno recibe el <see cref="Actor"/> autenticado.</summary>
public interface ICreateUniversityUseCase
{
    Task<UniversityResponse> ExecuteAsync(CreateUniversityCommand command, Actor actor, CancellationToken cancellationToken = default);
}

public interface IGetUniversityByIdUseCase
{
    Task<UniversityResponse> ExecuteAsync(GetUniversityByIdQuery query, Actor actor, CancellationToken cancellationToken = default);
}

public interface IListUniversitiesUseCase
{
    Task<IReadOnlyList<UniversityResponse>> ExecuteAsync(ListUniversitiesQuery query, Actor actor, CancellationToken cancellationToken = default);
}

public interface IUpdateUniversityUseCase
{
    Task<UniversityResponse> ExecuteAsync(UpdateUniversityCommand command, Actor actor, CancellationToken cancellationToken = default);
}

public interface IDeleteUniversityUseCase
{
    Task ExecuteAsync(DeleteUniversityCommand command, Actor actor, CancellationToken cancellationToken = default);
}
