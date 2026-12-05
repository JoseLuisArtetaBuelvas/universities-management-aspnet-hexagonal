namespace UniversitiesManagement.Application.Dtos.Commands;

/// <summary>Registro público: siempre crea un usuario MEMBER.</summary>
public sealed record RegisterUserCommand(string? Name, string? Email, string? Password);

/// <summary>Creación por un ADMIN, que elige el rol.</summary>
public sealed record CreateUserCommand(string? Name, string? Email, string? Password, string? Role);

/// <summary>
/// Actualización de un usuario. Password, Role y Status son opcionales: si llegan vacíos no cambian.
/// </summary>
public sealed record UpdateUserCommand(
    Guid Id, string? Name, string? Email, string? Password, string? Role, string? Status);

/// <summary>Eliminar un usuario.</summary>
public sealed record DeleteUserCommand(Guid Id);

/// <summary>Iniciar sesión con correo y contraseña.</summary>
public sealed record LoginCommand(string? Email, string? Password);
