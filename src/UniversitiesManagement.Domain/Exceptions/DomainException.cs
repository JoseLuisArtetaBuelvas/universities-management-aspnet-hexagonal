namespace UniversitiesManagement.Domain.Exceptions;

/// <summary>
/// Base de todas las excepciones del dominio. <see cref="Code"/> es un identificador estable
/// que la capa REST traduce a un código HTTP sin conocer cada excepción concreta.
/// </summary>
public abstract class DomainException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}
