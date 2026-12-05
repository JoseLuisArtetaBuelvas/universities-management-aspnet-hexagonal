namespace UniversitiesManagement.Application.Dtos.Response;

/// <summary>Universidad lista para entregar a un punto de entrada.</summary>
public sealed record UniversityResponse(
    Guid Id,
    string Name,
    string Category,
    string Website,
    string Rector,
    string Email,
    string Access,
    string Phone,
    string City,
    int CareersCount,
    int CampusesCount,
    Guid? CreatedBy,
    DateTime CreatedAt,
    DateTime UpdatedAt);
