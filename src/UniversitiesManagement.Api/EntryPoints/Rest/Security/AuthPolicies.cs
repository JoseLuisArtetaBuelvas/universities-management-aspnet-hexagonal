namespace UniversitiesManagement.Api.EntryPoints.Rest.Security;

/// <summary>Roles y políticas usados en los atributos [Authorize] de los controladores.</summary>
public static class AuthPolicies
{
    public const string Admin = "ADMIN";
    public const string AdminOrReviewer = "AdminOrReviewer";
}
