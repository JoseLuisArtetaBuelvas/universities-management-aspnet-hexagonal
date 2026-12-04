using UniversitiesManagement.Domain.Constants;

namespace UniversitiesManagement.Domain.ValueObjects;

/// <summary>Ciudad de la sede principal: obligatoria, entre 3 y 100 caracteres.</summary>
public sealed record CityName
{
    public string Value { get; }

    public CityName(string? value) =>
        Value = Guard.Text(value, "ciudad", UniversityConstants.CityMinLength, UniversityConstants.CityMaxLength);

    public override string ToString() => Value;
}
