using UniversitiesManagement.Api.EntryPoints.Rest.V1.Dtos.Request;
using UniversitiesManagement.Api.EntryPoints.Rest.V1.Dtos.Response;
using UniversitiesManagement.Application.Dtos.Commands;
using UniversitiesManagement.Application.Dtos.Request;
using UniversitiesManagement.Application.Dtos.Response;

namespace UniversitiesManagement.Api.EntryPoints.Rest.V1.Mappers;

/// <summary>Traduce los DTO REST de universidades a commands de aplicación y las respuestas de vuelta.</summary>
public static class UniversityRestMapper
{
    public static CreateUniversityCommand ToCreateCommand(UniversityRequest request) => new(ToData(request));

    public static UpdateUniversityCommand ToUpdateCommand(Guid id, UniversityRequest request) => new(id, ToData(request));

    public static UniversityRestResponse ToRest(UniversityResponse university) => new(
        university.Id, university.Name, university.Category, university.Website, university.Rector,
        university.Email, university.Access, university.Phone, university.City, university.CareersCount,
        university.CampusesCount, university.CreatedBy, university.CreatedAt, university.UpdatedAt);

    private static UniversityDataRequest ToData(UniversityRequest request) => new(
        request.Name, request.Category, request.Website, request.Rector, request.Email,
        request.Access, request.Phone, request.City, request.CareersCount, request.CampusesCount);
}
