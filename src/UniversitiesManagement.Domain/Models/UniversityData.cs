using UniversitiesManagement.Domain.Enums;
using UniversitiesManagement.Domain.ValueObjects;

namespace UniversitiesManagement.Domain.Models;

/// <summary>Atributos de negocio del Ejercicio 2, ya validados uno a uno por sus value objects.</summary>
public sealed record UniversityData(
    UniversityName Name,
    UniversityCategory Category,
    WebsiteUrl Website,
    RectorName Rector,
    EmailAddress Email,
    UniversityAccess Access,
    PhoneNumber Phone,
    CityName City,
    CareersCount CareersCount,
    CampusesCount CampusesCount);
