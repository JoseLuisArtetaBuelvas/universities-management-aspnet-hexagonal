using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using UniversitiesManagement.Domain.Enums;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Ports.Out;
using UniversitiesManagement.Domain.ValueObjects;
using UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Config;

namespace UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Seed;

/// <summary>Crea el esquema si no existe y carga el administrador y universidades de ejemplo.</summary>
public sealed partial class DatabaseInitializer(
    UniversitiesDbContext context,
    PostgreSqlOptions database,
    SeedOptions seed,
    IUserRepositoryPort users,
    IUniversityRepositoryPort universities,
    IPasswordHasherPort hasher,
    IClockPort clock,
    ILogger<DatabaseInitializer> logger)
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await CreateSchemaAsync(cancellationToken);
        var adminId = await SeedAdminAsync(cancellationToken);
        await SeedUniversitiesAsync(adminId, cancellationToken);
    }

    private async Task CreateSchemaAsync(CancellationToken cancellationToken)
    {
        if (!SafeIdentifier().IsMatch(database.Schema))
        {
            throw new InvalidOperationException($"DB_SCHEMA '{database.Schema}' no es un identificador válido.");
        }
        await using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("schema.sql")
            ?? throw new InvalidOperationException("No se encontró el recurso schema.sql.");
        using var reader = new StreamReader(stream);
        var script = (await reader.ReadToEndAsync(cancellationToken)).Replace("{schema}", database.Schema);
        await context.Database.ExecuteSqlRawAsync(script, cancellationToken);
        logger.LogInformation("Esquema '{Schema}' verificado.", database.Schema);
    }

    private async Task<Guid?> SeedAdminAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(seed.AdminEmail) || string.IsNullOrWhiteSpace(seed.AdminPassword))
        {
            logger.LogWarning("ADMIN_EMAIL/ADMIN_PASSWORD no definidos: no se crea el administrador inicial.");
            return null;
        }
        var email = new EmailAddress(seed.AdminEmail);
        var existing = await users.FindByEmailAsync(email, cancellationToken);
        if (existing is not null)
        {
            return existing.Id;
        }
        var admin = User.Create(new PersonName(seed.AdminName), email,
            hasher.Hash(new PlainPassword(seed.AdminPassword)), UserRole.ADMIN, clock.UtcNow);
        await users.SaveAsync(admin, cancellationToken);
        logger.LogInformation("Administrador inicial creado.");
        return admin.Id;
    }

    private async Task SeedUniversitiesAsync(Guid? adminId, CancellationToken cancellationToken)
    {
        if (!seed.SeedSampleUniversities || adminId is null
            || (await universities.FindAllAsync(new UniversityFilter(), cancellationToken)).Count > 0)
        {
            return;
        }
        var now = clock.UtcNow;
        foreach (var data in SampleUniversities())
        {
            await universities.SaveAsync(University.Create(data, adminId.Value, now), cancellationToken);
        }
        logger.LogInformation("Universidades de ejemplo cargadas.");
    }

    private static IEnumerable<UniversityData> SampleUniversities() =>
    [
        Sample("Universidad de Cartagena", UniversityCategory.PUBLICA, "https://www.unicartagena.edu.co",
            "William Malkun Castillejo", "rectoria@unicartagena.edu.co", UniversityAccess.ICFES, "6056699800", "Cartagena", 40, 4),
        Sample("Universidad del Valle", UniversityCategory.PUBLICA, "https://www.univalle.edu.co",
            "Guillermo Murillo Vargas", "rectoria@univalle.edu.co", UniversityAccess.ICFES, "6023212100", "Cali", 65, 8),
        Sample("Pontificia Universidad Javeriana", UniversityCategory.PRIVADA, "https://www.javeriana.edu.co",
            "Luis Fernando Munera", "contacto@javeriana.edu.co", UniversityAccess.INGRESO_DIRECTO, "6013208320", "Bogota", 45, 2),
    ];

    private static UniversityData Sample(string name, UniversityCategory category, string web, string rector,
        string email, UniversityAccess access, string phone, string city, int careers, int campuses) =>
        new(new UniversityName(name), category, new WebsiteUrl(web), new RectorName(rector), new EmailAddress(email),
            access, new PhoneNumber(phone), new CityName(city), new CareersCount(careers), new CampusesCount(campuses));

    [GeneratedRegex("^[a-z_][a-z0-9_]{0,62}$")]
    private static partial Regex SafeIdentifier();
}
