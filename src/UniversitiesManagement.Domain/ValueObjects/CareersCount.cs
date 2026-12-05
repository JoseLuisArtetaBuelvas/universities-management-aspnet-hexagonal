using UniversitiesManagement.Domain.Constants;

namespace UniversitiesManagement.Domain.ValueObjects;

/// <summary>Número de carreras ofrecidas: entero entre 0 y 1000.</summary>
public sealed record CareersCount
{
    public int Value { get; }

    public CareersCount(int value) =>
        Value = Guard.Range(value, "numeroCarreras", 0, UniversityConstants.MaxCareers);

    public override string ToString() => Value.ToString();
}
