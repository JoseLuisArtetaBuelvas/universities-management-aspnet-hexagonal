using UniversitiesManagement.Application.Dtos.Response;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Ports.Out;

namespace UniversitiesManagement.Application.Mappers;

/// <summary>Convierte el modelo de usuario en respuestas. Nunca expone la contraseña.</summary>
public static class UserApplicationMapper
{
    public static UserResponse ToResponse(User user) => new(
        user.Id,
        user.Name.Value,
        user.Email.Value,
        user.Role.ToString(),
        user.Status.ToString(),
        user.CreatedAt,
        user.UpdatedAt);

    public static LoginResponse ToLoginResponse(User user, AccessToken token) =>
        new(token.Value, "Bearer", token.ExpiresAt, ToResponse(user));
}
