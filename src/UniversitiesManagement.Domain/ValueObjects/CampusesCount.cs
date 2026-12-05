using UniversitiesManagement.Domain.Constants;

namespace UniversitiesManagement.Domain.ValueObjects;

/// <summary>Número de sedes: entero entre 0 y 200.</summary>
public sealed record CampusesCount
{
    public int Value { get; }

    public CampusesCount(int value) =>
        Value = Guard.Range(value, "numSedes", 0, UniversityConstants.MaxCampuses);

    public override string ToString() => Value.ToString();
}
