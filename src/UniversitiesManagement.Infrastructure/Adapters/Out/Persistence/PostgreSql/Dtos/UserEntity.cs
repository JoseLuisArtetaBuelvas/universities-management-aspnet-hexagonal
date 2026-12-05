namespace UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Dtos;

/// <summary>Fila de la tabla users. Es el DTO de request/response de la base de datos.</summary>
public sealed class UserEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
