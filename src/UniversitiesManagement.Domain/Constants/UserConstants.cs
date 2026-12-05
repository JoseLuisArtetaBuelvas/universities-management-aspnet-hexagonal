namespace UniversitiesManagement.Domain.Constants;

/// <summary>Límites de los datos de un usuario.</summary>
public static class UserConstants
{
    public const int NameMinLength = 3;
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 150;
    public const int PasswordMinLength = 8;
    public const int PasswordMaxLength = 72; // BCrypt solo usa los primeros 72 bytes
}
