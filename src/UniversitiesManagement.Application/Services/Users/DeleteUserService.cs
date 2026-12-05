using UniversitiesManagement.Application.Dtos.Commands;
using UniversitiesManagement.Application.Ports.In;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Policies;
using UniversitiesManagement.Domain.Ports.Out;

namespace UniversitiesManagement.Application.Services.Users;

public sealed class DeleteUserService(IUserRepositoryPort users) : IDeleteUserUseCase
{
    public async Task ExecuteAsync(DeleteUserCommand command, Actor actor, CancellationToken cancellationToken = default)
    {
        AccessPolicy.EnsureCanDeleteUser(actor, command.Id);
        _ = await users.FindByIdAsync(command.Id, cancellationToken) ?? throw new UserNotFoundException(command.Id);
        await users.DeleteAsync(command.Id, cancellationToken);
    }
}
