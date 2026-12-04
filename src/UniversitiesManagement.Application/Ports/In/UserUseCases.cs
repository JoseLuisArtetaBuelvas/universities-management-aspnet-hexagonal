using UniversitiesManagement.Application.Dtos.Commands;
using UniversitiesManagement.Application.Dtos.Queries;
using UniversitiesManagement.Application.Dtos.Response;
using UniversitiesManagement.Domain.Models;

namespace UniversitiesManagement.Application.Ports.In;

/// <summary>Puertos de entrada de usuarios y autenticación.</summary>
public interface ILoginUseCase
{
    Task<LoginResponse> ExecuteAsync(LoginCommand command, CancellationToken cancellationToken = default);
}

public interface IRegisterUserUseCase
{
    Task<UserResponse> ExecuteAsync(RegisterUserCommand command, CancellationToken cancellationToken = default);
}

public interface ICreateUserUseCase
{
    Task<UserResponse> ExecuteAsync(CreateUserCommand command, Actor actor, CancellationToken cancellationToken = default);
}

public interface IGetUserByIdUseCase
{
    Task<UserResponse> ExecuteAsync(GetUserByIdQuery query, Actor actor, CancellationToken cancellationToken = default);
}

public interface IListUsersUseCase
{
    Task<IReadOnlyList<UserResponse>> ExecuteAsync(ListUsersQuery query, Actor actor, CancellationToken cancellationToken = default);
}

public interface IUpdateUserUseCase
{
    Task<UserResponse> ExecuteAsync(UpdateUserCommand command, Actor actor, CancellationToken cancellationToken = default);
}

public interface IDeleteUserUseCase
{
    Task ExecuteAsync(DeleteUserCommand command, Actor actor, CancellationToken cancellationToken = default);
}
