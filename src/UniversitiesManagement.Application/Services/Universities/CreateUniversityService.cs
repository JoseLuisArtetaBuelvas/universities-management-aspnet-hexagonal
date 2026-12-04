using UniversitiesManagement.Application.Dtos.Commands;
using UniversitiesManagement.Application.Dtos.Response;
using UniversitiesManagement.Application.Mappers;
using UniversitiesManagement.Application.Ports.In;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Policies;
using UniversitiesManagement.Domain.Ports.Out;

namespace UniversitiesManagement.Application.Services.Universities;

public sealed class CreateUniversityService(IUniversityRepositoryPort repository, IClockPort clock)
    : ICreateUniversityUseCase
{
    public async Task<UniversityResponse> ExecuteAsync(
        CreateUniversityCommand command, Actor actor, CancellationToken cancellationToken = default)
    {
        AccessPolicy.EnsureCanManageUniversities(actor);
        var data = UniversityApplicationMapper.ToData(command.Data);

        if (await repository.FindByNameAsync(data.Name, cancellationToken) is not null)
        {
            throw new UniversityAlreadyExistsException(data.Name.Value);
        }

        var university = University.Create(data, actor.UserId, clock.UtcNow);
        var saved = await repository.SaveAsync(university, cancellationToken);
        return UniversityApplicationMapper.ToResponse(saved);
    }
}
