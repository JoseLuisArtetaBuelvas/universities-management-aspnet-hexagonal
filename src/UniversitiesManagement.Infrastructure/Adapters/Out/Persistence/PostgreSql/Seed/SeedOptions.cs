namespace UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Seed;

/// <summary>
/// Datos de la carga inicial. El administrador de prueba se crea solo si ADMIN_EMAIL y
/// ADMIN_PASSWORD están definidos en el entorno; sus credenciales no viven en el repositorio.
/// </summary>
public sealed class SeedOptions
{
    public string AdminName { get; set; } = "Administrador";
    public string? AdminEmail { get; set; }
    public string? AdminPassword { get; set; }
    public bool SeedSampleUniversities { get; set; } = true;
}
