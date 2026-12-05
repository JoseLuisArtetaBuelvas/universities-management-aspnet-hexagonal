namespace UniversitiesManagement.Infrastructure.Adapters.Out.Security.Jwt;

/// <summary>Nombres de los claims que viajan en el token. El punto de entrada los lee con los mismos nombres.</summary>
public static class JwtClaimNames
{
    public const string Subject = "sub";
    public const string Email = "email";
    public const string Name = "name";
    public const string Role = "role";
}
