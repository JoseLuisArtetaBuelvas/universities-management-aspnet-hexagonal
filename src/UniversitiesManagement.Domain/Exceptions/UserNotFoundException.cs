namespace UniversitiesManagement.Domain.Exceptions;

public sealed class UserNotFoundException(Guid id)
    : DomainException("USER_NOT_FOUND", $"No existe un usuario con id '{id}'.");
