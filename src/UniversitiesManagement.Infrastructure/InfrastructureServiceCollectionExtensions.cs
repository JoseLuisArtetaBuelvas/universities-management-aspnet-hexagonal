using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using UniversitiesManagement.Domain.Ports.Out;
using UniversitiesManagement.Infrastructure.Adapters.Out.Clock;
using UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Adapters;
using UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Config;
using UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Seed;
using UniversitiesManagement.Infrastructure.Adapters.Out.Security;
using UniversitiesManagement.Infrastructure.Adapters.Out.Security.Jwt;

namespace UniversitiesManagement.Infrastructure;

/// <summary>
/// Conecta cada puerto de salida con su adaptador y lee la configuración de las variables de
/// entorno (las mismas que se definen en Render).
/// </summary>
public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var database = ReadDatabase(configuration);
        services.AddSingleton(database);
        services.AddSingleton(ReadSeed(configuration));
        services.AddOptions<JwtOptions>().Configure(options => ReadJwt(configuration, options))
            .Validate(options => { options.Validate(); return true; }).ValidateOnStart();

        services.AddDbContext<UniversitiesDbContext>(options =>
            options.UseNpgsql(database.BuildConnectionString(),
                npgsql => npgsql.EnableRetryOnFailure(3)));

        services.AddSingleton<IClockPort, SystemClockAdapter>();
        services.AddSingleton<IPasswordHasherPort, BCryptPasswordHasherAdapter>();
        services.AddSingleton<ITokenGeneratorPort, JwtTokenGeneratorAdapter>();
        services.AddScoped<IUserRepositoryPort, UserPostgreSqlAdapter>();
        services.AddScoped<IUniversityRepositoryPort, UniversityPostgreSqlAdapter>();
        services.AddScoped<DatabaseInitializer>();
        return services;
    }

    /// <summary>Crea el esquema y la carga inicial. Se llama una vez al arrancar la API.</summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider provider, CancellationToken cancellationToken = default)
    {
        await using var scope = provider.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().InitializeAsync(cancellationToken);
    }

    public static JwtOptions GetJwtOptions(this IServiceProvider provider) =>
        provider.GetRequiredService<IOptions<JwtOptions>>().Value;

    private static PostgreSqlOptions ReadDatabase(IConfiguration configuration) => new()
    {
        Host = configuration["DB_HOST"] ?? "localhost",
        Port = int.TryParse(configuration["DB_PORT"], out var port) ? port : 5432,
        Database = configuration["DB_NAME"] ?? "postgres",
        Username = configuration["DB_USERNAME"] ?? "postgres",
        Password = configuration["DB_PASSWORD"] ?? string.Empty,
        SslMode = configuration["DB_SSL_MODE"] ?? "Prefer",
        Schema = configuration["DB_SCHEMA"] ?? "universidades_aspnet",
    };

    private static SeedOptions ReadSeed(IConfiguration configuration) => new()
    {
        AdminName = configuration["ADMIN_NAME"] ?? "Administrador",
        AdminEmail = configuration["ADMIN_EMAIL"],
        AdminPassword = configuration["ADMIN_PASSWORD"],
        SeedSampleUniversities = !string.Equals(configuration["SEED_SAMPLE_UNIVERSITIES"], "false", StringComparison.OrdinalIgnoreCase),
    };

    private static void ReadJwt(IConfiguration configuration, JwtOptions options)
    {
        options.Secret = configuration["JWT_SECRET"] ?? string.Empty;
        options.Issuer = configuration["JWT_ISSUER"] ?? options.Issuer;
        options.Audience = configuration["JWT_AUDIENCE"] ?? options.Audience;
        if (int.TryParse(configuration["JWT_EXPIRATION_MINUTES"], out var minutes))
        {
            options.ExpirationMinutes = minutes;
        }
    }
}
