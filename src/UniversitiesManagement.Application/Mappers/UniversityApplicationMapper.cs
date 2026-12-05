using UniversitiesManagement.Application.Dtos.Request;
using UniversitiesManagement.Application.Dtos.Response;
using UniversitiesManagement.Domain.Constants;
using UniversitiesManagement.Domain.Enums;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.ValueObjects;

namespace UniversitiesManagement.Application.Mappers;

/// <summary>Convierte entre los DTO de aplicación y el modelo de dominio de universidad.</summary>
public static class UniversityApplicationMapper
{
    /// <summary>Crea los value objects; cualquier dato inválido lanza InvalidValueException.</summary>
    public static UniversityData ToData(UniversityDataRequest request) => new(
        new UniversityName(request.Name),
        EnumParser.Parse<UniversityCategory>(request.Category, "categoria"),
        new WebsiteUrl(request.Website),
        new RectorName(request.Rector),
        new EmailAddress(request.Email, "email", UniversityConstants.EmailMaxLength),
        EnumParser.Parse<UniversityAccess>(request.Access, "acceso"),
        new PhoneNumber(request.Phone),
        new CityName(request.City),
        new CareersCount(request.CareersCount),
        new CampusesCount(request.CampusesCount));

    public static UniversityResponse ToResponse(University university) => new(
        university.Id,
        university.Name.Value,
        university.Category.ToString(),
        university.Website.Value,
        university.Rector.Value,
        university.Email.Value,
        university.Access.ToString(),
        university.Phone.Value,
        university.City.Value,
        university.CareersCount.Value,
        university.CampusesCount.Value,
        university.CreatedBy,
        university.CreatedAt,
        university.UpdatedAt);
}
