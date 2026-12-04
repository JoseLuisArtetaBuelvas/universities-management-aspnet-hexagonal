using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Adapters;

internal static class UniqueViolation
{
    /// <summary>True si PostgreSQL rechazó la escritura por un índice único (código 23505).</summary>
    public static bool Matches(DbUpdateException exception) =>
        exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}
