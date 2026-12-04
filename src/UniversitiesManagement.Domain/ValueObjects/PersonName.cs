using UniversitiesManagement.Domain.Constants;

namespace UniversitiesManagement.Domain.ValueObjects;

/// <summary>Nombre de un usuario: obligatorio, entre 3 y 100 caracteres.</summary>
public sealed record PersonName
{
    public string Value { get; }

    public PersonName(string? value) =>
        Value = Guard.Text(value, "nombre", UserConstants.NameMinLength, UserConstants.NameMaxLength);

    public override string ToString() => Value;
}
