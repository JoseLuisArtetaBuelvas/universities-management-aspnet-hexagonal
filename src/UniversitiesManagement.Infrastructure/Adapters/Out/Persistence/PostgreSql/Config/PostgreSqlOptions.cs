using Npgsql;

namespace UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Config;

/// <summary>
/// Datos de conexión a PostgreSQL. Se leen de variables de entorno (DB_HOST, DB_PORT, DB_NAME,
/// DB_USERNAME, DB_PASSWORD, DB_SSL_MODE, DB_SCHEMA) para no guardar credenciales en el repositorio.
/// </summary>
public sealed class PostgreSqlOptions
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5432;
    public string Database { get; set; } = "postgres";
    public string Username { get; set; } = "postgres";
    public string Password { get; set; } = string.Empty;
    public string SslMode { get; set; } = "Prefer";
    public string Schema { get; set; } = "universidades_aspnet";

    public string BuildConnectionString()
    {
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = Host,
            Port = Port,
            Database = Database,
            Username = Username,
            Password = Password,
            SslMode = Enum.Parse<SslMode>(SslMode, ignoreCase: true),
            // El pooler de Supabase en modo sesión limita las conexiones del plan gratuito.
            MaxPoolSize = 5,
        };
        return builder.ConnectionString;
    }
}
