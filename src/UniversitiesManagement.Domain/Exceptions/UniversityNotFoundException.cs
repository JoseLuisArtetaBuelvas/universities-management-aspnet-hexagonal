namespace UniversitiesManagement.Domain.Exceptions;

public sealed class UniversityNotFoundException(Guid id)
    : DomainException("UNIVERSITY_NOT_FOUND", $"No existe una universidad con id '{id}'.");
