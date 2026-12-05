using UniversitiesManagement.Application.Dtos.Commands;
using UniversitiesManagement.Application.Dtos.Response;
using UniversitiesManagement.Application.Mappers;
using UniversitiesManagement.Application.Ports.In;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Policies;
using UniversitiesManagement.Domain.Ports.Out;

namespace UniversitiesManagement.Application.Services.Universities;

public sealed class UpdateUniversityService(IUniversityRepositoryPort repository, IClockPort clock)
    : IUpdateUniversityUseCase
{
    public async Task<UniversityResponse> ExecuteAsync(
        UpdateUniversityCommand command, Actor actor, CancellationToken cancellationToken = default)
    {
        AccessPolicy.EnsureCanManageUniversities(actor);
        var university = await repository.FindByIdAsync(command.Id, cancellationToken)
            ?? throw new UniversityNotFoundException(command.Id);
        var data = UniversityApplicationMapper.ToData(command.Data);

        var sameName = await repository.FindByNameAsync(data.Name, cancellationToken);
        if (sameName is not null && sameName.Id != university.Id)
        {
            throw new UniversityAlreadyExistsException(data.Name.Value);
        }

        university.Update(data, clock.UtcNow);
        var updated = await repository.UpdateAsync(university, cancellationToken);
        return UniversityApplicationMapper.ToResponse(updated);
    }
}
