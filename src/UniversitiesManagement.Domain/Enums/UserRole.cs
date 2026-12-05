namespace UniversitiesManagement.Domain.Enums;

/// <summary>
/// ADMIN gestiona usuarios y universidades. REVIEWER consulta usuarios y universidades.
/// MEMBER consulta universidades y administra solo su propia cuenta.
/// </summary>
public enum UserRole
{
    ADMIN,
    MEMBER,
    REVIEWER,
}
