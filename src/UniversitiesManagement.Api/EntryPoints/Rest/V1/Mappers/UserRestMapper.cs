using UniversitiesManagement.Api.EntryPoints.Rest.V1.Dtos.Request;
using UniversitiesManagement.Api.EntryPoints.Rest.V1.Dtos.Response;
using UniversitiesManagement.Application.Dtos.Commands;
using UniversitiesManagement.Application.Dtos.Response;

namespace UniversitiesManagement.Api.EntryPoints.Rest.V1.Mappers;

/// <summary>Traduce los DTO REST de usuarios a commands de aplicación y las respuestas de vuelta.</summary>
public static class UserRestMapper
{
    public static LoginCommand ToCommand(LoginRequest request) => new(request.Email, request.Password);

    public static RegisterUserCommand ToCommand(RegisterUserRequest request) =>
        new(request.Name, request.Email, request.Password);

    public static CreateUserCommand ToCommand(CreateUserRequest request) =>
        new(request.Name, request.Email, request.Password, request.Role);

    public static UpdateUserCommand ToCommand(Guid id, UpdateUserRequest request) =>
        new(id, request.Name, request.Email, request.Password, request.Role, request.Status);

    public static UserRestResponse ToRest(UserResponse user) =>
        new(user.Id, user.Name, user.Email, user.Role, user.Status, user.CreatedAt, user.UpdatedAt);

    public static LoginRestResponse ToRest(LoginResponse login) =>
        new(login.AccessToken, login.TokenType, login.ExpiresAt, ToRest(login.User));
}
