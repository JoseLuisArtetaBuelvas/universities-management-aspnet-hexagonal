namespace UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Dtos;

/// <summary>Fila de la tabla universities.</summary>
public sealed class UniversityEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string Rector { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Access { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int CareersCount { get; set; }
    public int CampusesCount { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
