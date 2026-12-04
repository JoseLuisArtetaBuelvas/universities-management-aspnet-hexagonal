namespace UniversitiesManagement.Application.Dtos.Response;

/// <summary>Usuario sin su contraseña ni su hash.</summary>
public sealed record UserResponse(
    Guid Id,
    string Name,
    string Email,
    string Role,
    string Status,
    DateTime CreatedAt,
    DateTime UpdatedAt);
