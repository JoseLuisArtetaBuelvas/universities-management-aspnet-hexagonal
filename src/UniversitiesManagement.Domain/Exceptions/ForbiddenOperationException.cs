namespace UniversitiesManagement.Domain.Exceptions;

/// <summary>El usuario autenticado no tiene permiso para la operación pedida.</summary>
public sealed class ForbiddenOperationException(string message)
    : DomainException("FORBIDDEN_OPERATION", message);
