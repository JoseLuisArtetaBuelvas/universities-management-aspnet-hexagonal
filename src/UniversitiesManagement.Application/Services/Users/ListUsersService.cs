using UniversitiesManagement.Application.Dtos.Queries;
using UniversitiesManagement.Application.Dtos.Response;
using UniversitiesManagement.Application.Mappers;
using UniversitiesManagement.Application.Ports.In;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Policies;
using UniversitiesManagement.Domain.Ports.Out;

namespace UniversitiesManagement.Application.Services.Users;

public sealed class ListUsersService(IUserRepositoryPort users) : IListUsersUseCase
{
    public async Task<IReadOnlyList<UserResponse>> ExecuteAsync(ListUsersQuery query, Actor actor, CancellationToken cancellationToken = default)
    {
        AccessPolicy.EnsureCanListUsers(actor);
        var all = await users.FindAllAsync(cancellationToken);
        return all.Select(UserApplicationMapper.ToResponse).ToList();
    }
}
