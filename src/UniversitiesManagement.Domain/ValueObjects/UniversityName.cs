using UniversitiesManagement.Domain.Constants;

namespace UniversitiesManagement.Domain.ValueObjects;

/// <summary>Nombre de la universidad: obligatorio, entre 3 y 100 caracteres, único en el sistema.</summary>
public sealed record UniversityName
{
    public string Value { get; }

    public UniversityName(string? value) =>
        Value = Guard.Text(value, "nombre", UniversityConstants.NameMinLength, UniversityConstants.NameMaxLength);

    public override string ToString() => Value;
}
