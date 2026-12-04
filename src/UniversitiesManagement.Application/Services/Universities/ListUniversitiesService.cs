using UniversitiesManagement.Application.Dtos.Queries;
using UniversitiesManagement.Application.Dtos.Response;
using UniversitiesManagement.Application.Mappers;
using UniversitiesManagement.Application.Ports.In;
using UniversitiesManagement.Domain.Enums;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Ports.Out;

namespace UniversitiesManagement.Application.Services.Universities;

public sealed class ListUniversitiesService(IUniversityRepositoryPort repository) : IListUniversitiesUseCase
{
    public async Task<IReadOnlyList<UniversityResponse>> ExecuteAsync(
        ListUniversitiesQuery query, Actor actor, CancellationToken cancellationToken = default)
    {
        var category = string.IsNullOrWhiteSpace(query.Category)
            ? (UniversityCategory?)null
            : EnumParser.Parse<UniversityCategory>(query.Category, "categoria");
        var city = string.IsNullOrWhiteSpace(query.City) ? null : query.City.Trim();

        var universities = await repository.FindAllAsync(new UniversityFilter(city, category), cancellationToken);
        return universities.Select(UniversityApplicationMapper.ToResponse).ToList();
    }
}
