using UniversitiesManagement.Domain.Enums;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.ValueObjects;

namespace UniversitiesManagement.Domain.Models;

/// <summary>
/// Entidad principal del Ejercicio 2. Guarda quién la registró (<see cref="CreatedBy"/>), que es la
/// relación con <see cref="User"/>.
/// </summary>
public sealed class University
{
    public Guid Id { get; }
    public UniversityName Name { get; private set; }
    public UniversityCategory Category { get; private set; }
    public WebsiteUrl Website { get; private set; }
    public RectorName Rector { get; private set; }
    public EmailAddress Email { get; private set; }
    public UniversityAccess Access { get; private set; }
    public PhoneNumber Phone { get; private set; }
    public CityName City { get; private set; }
    public CareersCount CareersCount { get; private set; }
    public CampusesCount CampusesCount { get; private set; }
    public Guid? CreatedBy { get; }
    public DateTime CreatedAt { get; }
    public DateTime UpdatedAt { get; private set; }

    private University(Guid id, UniversityData data, Guid? createdBy, DateTime createdAt, DateTime updatedAt)
    {
        EnsureConsistency(data);
        Id = id;
        Name = data.Name;
        Category = data.Category;
        Website = data.Website;
        Rector = data.Rector;
        Email = data.Email;
        Access = data.Access;
        Phone = data.Phone;
        City = data.City;
        CareersCount = data.CareersCount;
        CampusesCount = data.CampusesCount;
        CreatedBy = createdBy;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    /// <summary>Registra una universidad nueva.</summary>
    public static University Create(UniversityData data, Guid createdBy, DateTime now) =>
        new(Guid.NewGuid(), data, createdBy, now, now);

    /// <summary>Reconstruye una universidad que ya estaba guardada.</summary>
    public static University Restore(Guid id, UniversityData data, Guid? createdBy, DateTime createdAt, DateTime updatedAt) =>
        new(id, data, createdBy, createdAt, updatedAt);

    /// <summary>Reemplaza todos los atributos de negocio.</summary>
    public void Update(UniversityData data, DateTime now)
    {
        EnsureConsistency(data);
        Name = data.Name;
        Category = data.Category;
        Website = data.Website;
        Rector = data.Rector;
        Email = data.Email;
        Access = data.Access;
        Phone = data.Phone;
        City = data.City;
        CareersCount = data.CareersCount;
        CampusesCount = data.CampusesCount;
        UpdatedAt = now;
    }

    /// <summary>Regla entre campos: si ofrece carreras, debe tener al menos una sede donde dictarlas.</summary>
    private static void EnsureConsistency(UniversityData data)
    {
        if (data.CareersCount.Value > 0 && data.CampusesCount.Value == 0)
        {
            throw new InvalidValueException(
                "numSedes", "Una universidad que ofrece carreras debe tener al menos una sede.");
        }
    }
}
