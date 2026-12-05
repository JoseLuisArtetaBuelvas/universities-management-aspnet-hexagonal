namespace UniversitiesManagement.Domain.Exceptions;

public sealed class UserAlreadyExistsException(string email)
    : DomainException("USER_ALREADY_EXISTS", $"Ya existe un usuario con el correo '{email}'.");
