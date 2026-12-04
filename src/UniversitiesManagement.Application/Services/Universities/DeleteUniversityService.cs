using UniversitiesManagement.Application.Dtos.Commands;
using UniversitiesManagement.Application.Ports.In;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Policies;
using UniversitiesManagement.Domain.Ports.Out;

namespace UniversitiesManagement.Application.Services.Universities;

public sealed class DeleteUniversityService(IUniversityRepositoryPort repository) : IDeleteUniversityUseCase
{
    public async Task ExecuteAsync(DeleteUniversityCommand command, Actor actor, CancellationToken cancellationToken = default)
    {
        AccessPolicy.EnsureCanManageUniversities(actor);
        _ = await repository.FindByIdAsync(command.Id, cancellationToken)
            ?? throw new UniversityNotFoundException(command.Id);
        await repository.DeleteAsync(command.Id, cancellationToken);
    }
}
