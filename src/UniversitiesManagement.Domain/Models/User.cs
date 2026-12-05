using UniversitiesManagement.Domain.Enums;
using UniversitiesManagement.Domain.ValueObjects;

namespace UniversitiesManagement.Domain.Models;

/// <summary>Usuario del sistema (id, clave, nombre, rol), más correo para iniciar sesión y estado.</summary>
public sealed class User
{
    public Guid Id { get; }
    public PersonName Name { get; private set; }
    public EmailAddress Email { get; private set; }
    public PasswordHash Password { get; private set; }
    public UserRole Role { get; private set; }
    public UserStatus Status { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime UpdatedAt { get; private set; }

    private User(Guid id, PersonName name, EmailAddress email, PasswordHash password,
        UserRole role, UserStatus status, DateTime createdAt, DateTime updatedAt)
    {
        Id = id;
        Name = name;
        Email = email;
        Password = password;
        Role = role;
        Status = status;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    /// <summary>Crea un usuario activo.</summary>
    public static User Create(PersonName name, EmailAddress email, PasswordHash password, UserRole role, DateTime now) =>
        new(Guid.NewGuid(), name, email, password, role, UserStatus.ACTIVE, now, now);

    /// <summary>Reconstruye un usuario que ya estaba guardado.</summary>
    public static User Restore(Guid id, PersonName name, EmailAddress email, PasswordHash password,
        UserRole role, UserStatus status, DateTime createdAt, DateTime updatedAt) =>
        new(id, name, email, password, role, status, createdAt, updatedAt);

    /// <summary>Solo las cuentas activas pueden iniciar sesión.</summary>
    public bool CanLogIn => Status == UserStatus.ACTIVE;

    public void UpdateProfile(PersonName name, EmailAddress email, DateTime now)
    {
        Name = name;
        Email = email;
        UpdatedAt = now;
    }

    public void ChangePassword(PasswordHash password, DateTime now)
    {
        Password = password;
        UpdatedAt = now;
    }

    public void ChangeRole(UserRole role, DateTime now)
    {
        Role = role;
        UpdatedAt = now;
    }

    public void ChangeStatus(UserStatus status, DateTime now)
    {
        Status = status;
        UpdatedAt = now;
    }
}
