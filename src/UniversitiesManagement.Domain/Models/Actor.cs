using UniversitiesManagement.Domain.Enums;

namespace UniversitiesManagement.Domain.Models;

/// <summary>Quién ejecuta la operación: el usuario autenticado, tomado del JWT.</summary>
public sealed record Actor(Guid UserId, UserRole Role)
{
    public bool IsAdmin => Role == UserRole.ADMIN;
    public bool Is(Guid userId) => UserId == userId;
}
