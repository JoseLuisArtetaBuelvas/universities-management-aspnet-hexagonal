namespace UniversitiesManagement.Domain.Exceptions;

/// <summary>
/// Credenciales incorrectas o usuario que no puede iniciar sesión. El mensaje es el mismo en
/// ambos casos para no revelar qué correos están registrados.
/// </summary>
public sealed class InvalidCredentialsException()
    : DomainException("INVALID_CREDENTIALS", "Correo o contraseña incorrectos, o la cuenta no está activa.");
