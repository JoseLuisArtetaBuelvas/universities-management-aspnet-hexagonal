namespace UniversitiesManagement.Domain.Exceptions;

public sealed class UniversityAlreadyExistsException(string name)
    : DomainException("UNIVERSITY_ALREADY_EXISTS", $"Ya existe una universidad llamada '{name}'.");
