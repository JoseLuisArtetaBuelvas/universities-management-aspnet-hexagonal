using UniversitiesManagement.Application.Dtos.Queries;
using UniversitiesManagement.Application.Dtos.Response;
using UniversitiesManagement.Application.Mappers;
using UniversitiesManagement.Application.Ports.In;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Ports.Out;

namespace UniversitiesManagement.Application.Services.Universities;

/// <summary>Cualquier usuario autenticado puede consultar universidades.</summary>
public sealed class GetUniversityByIdService(IUniversityRepositoryPort repository) : IGetUniversityByIdUseCase
{
    public async Task<UniversityResponse> ExecuteAsync(
        GetUniversityByIdQuery query, Actor actor, CancellationToken cancellationToken = default)
    {
        var university = await repository.FindByIdAsync(query.Id, cancellationToken)
            ?? throw new UniversityNotFoundException(query.Id);
        return UniversityApplicationMapper.ToResponse(university);
    }
}
