using System.Security.Claims;
using UniversitiesManagement.Domain.Enums;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Infrastructure.Adapters.Out.Security.Jwt;

namespace UniversitiesManagement.Api.EntryPoints.Rest.Security;

/// <summary>Convierte el usuario del JWT ya validado en el <see cref="Actor"/> del dominio.</summary>
public static class ClaimsPrincipalExtensions
{
    public static Actor ToActor(this ClaimsPrincipal principal)
    {
        var subject = principal.FindFirstValue(JwtClaimNames.Subject);
        var role = principal.FindFirstValue(JwtClaimNames.Role);
        if (!Guid.TryParse(subject, out var userId) || !Enum.TryParse<UserRole>(role, out var userRole))
        {
            throw new InvalidCredentialsException();
        }
        return new Actor(userId, userRole);
    }
}
