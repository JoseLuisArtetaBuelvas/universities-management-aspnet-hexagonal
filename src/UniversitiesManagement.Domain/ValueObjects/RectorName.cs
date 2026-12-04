using UniversitiesManagement.Domain.Constants;

namespace UniversitiesManagement.Domain.ValueObjects;

/// <summary>Nombre del rector: obligatorio, entre 3 y 100 caracteres.</summary>
public sealed record RectorName
{
    public string Value { get; }

    public RectorName(string? value) =>
        Value = Guard.Text(value, "rector", UniversityConstants.RectorMinLength, UniversityConstants.RectorMaxLength);

    public override string ToString() => Value;
}
