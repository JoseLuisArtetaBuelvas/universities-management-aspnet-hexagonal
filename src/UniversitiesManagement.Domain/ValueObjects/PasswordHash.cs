using UniversitiesManagement.Domain.Exceptions;

namespace UniversitiesManagement.Domain.ValueObjects;

/// <summary>Hash de la contraseña tal como se guarda en la base de datos.</summary>
public sealed record PasswordHash
{
    public string Value { get; }

    public PasswordHash(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw InvalidValueException.Required("clave");
        }
        Value = value;
    }

    public override string ToString() => "********";
}
