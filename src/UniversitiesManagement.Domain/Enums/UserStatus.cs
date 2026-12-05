namespace UniversitiesManagement.Domain.Enums;

/// <summary>Solo un usuario ACTIVE puede iniciar sesión.</summary>
public enum UserStatus
{
    ACTIVE,
    INACTIVE,
    BLOCKED,
}
