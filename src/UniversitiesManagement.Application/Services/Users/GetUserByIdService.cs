using UniversitiesManagement.Application.Dtos.Queries;
using UniversitiesManagement.Application.Dtos.Response;
using UniversitiesManagement.Application.Mappers;
using UniversitiesManagement.Application.Ports.In;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Policies;
using UniversitiesManagement.Domain.Ports.Out;

namespace UniversitiesManagement.Application.Services.Users;

/// <summary>ADMIN y REVIEWER consultan cualquier usuario; un MEMBER solo a sí mismo.</summary>
public sealed class GetUserByIdService(IUserRepositoryPort users) : IGetUserByIdUseCase
{
    public async Task<UserResponse> ExecuteAsync(GetUserByIdQuery query, Actor actor, CancellationToken cancellationToken = default)
    {
        AccessPolicy.EnsureCanReadUser(actor, query.Id);
        var user = await users.FindByIdAsync(query.Id, cancellationToken) ?? throw new UserNotFoundException(query.Id);
        return UserApplicationMapper.ToResponse(user);
    }
}
