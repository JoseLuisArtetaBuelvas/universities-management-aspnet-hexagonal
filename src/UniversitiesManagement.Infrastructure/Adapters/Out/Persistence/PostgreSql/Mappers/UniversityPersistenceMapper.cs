using UniversitiesManagement.Domain.Constants;
using UniversitiesManagement.Domain.Enums;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.ValueObjects;
using UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Dtos;

namespace UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Mappers;

/// <summary>Convierte entre el modelo University y la fila de la tabla universities.</summary>
public static class UniversityPersistenceMapper
{
    public static UniversityEntity ToEntity(University university)
    {
        var entity = new UniversityEntity { Id = university.Id, CreatedBy = university.CreatedBy, CreatedAt = university.CreatedAt };
        CopyToEntity(university, entity);
        return entity;
    }

    /// <summary>Copia los campos que cambian en una actualización sobre una fila ya cargada.</summary>
    public static void CopyToEntity(University university, UniversityEntity entity)
    {
        entity.Name = university.Name.Value;
        entity.Category = university.Category.ToString();
        entity.Website = university.Website.Value;
        entity.Rector = university.Rector.Value;
        entity.Email = university.Email.Value;
        entity.Access = university.Access.ToString();
        entity.Phone = university.Phone.Value;
        entity.City = university.City.Value;
        entity.CareersCount = university.CareersCount.Value;
        entity.CampusesCount = university.CampusesCount.Value;
        entity.UpdatedAt = university.UpdatedAt;
    }

    public static University ToModel(UniversityEntity entity) => University.Restore(
        entity.Id,
        new UniversityData(
            new UniversityName(entity.Name),
            Enum.Parse<UniversityCategory>(entity.Category),
            new WebsiteUrl(entity.Website),
            new RectorName(entity.Rector),
            new EmailAddress(entity.Email, "email", UniversityConstants.EmailMaxLength),
            Enum.Parse<UniversityAccess>(entity.Access),
            new PhoneNumber(entity.Phone),
            new CityName(entity.City),
            new CareersCount(entity.CareersCount),
            new CampusesCount(entity.CampusesCount)),
        entity.CreatedBy,
        DateTime.SpecifyKind(entity.CreatedAt, DateTimeKind.Utc),
        DateTime.SpecifyKind(entity.UpdatedAt, DateTimeKind.Utc));
}
