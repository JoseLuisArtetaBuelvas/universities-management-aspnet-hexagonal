using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using UniversitiesManagement.Api.EntryPoints.Rest.Errors;
using UniversitiesManagement.Infrastructure;
using UniversitiesManagement.Infrastructure.Adapters.Out.Security.Jwt;

namespace UniversitiesManagement.Api.EntryPoints.Rest.Security;

/// <summary>
/// Aquí se valida el JWT de cada petición: firma, emisor, audiencia y expiración. Si falta o es
/// inválido responde 401; si el rol no alcanza, 403.
/// </summary>
public static class JwtAuthenticationSetup
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IServiceProvider>((options, provider) =>
            {
                var jwt = provider.GetJwtOptions();
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = JwtClaimNames.Name,
                    RoleClaimType = JwtClaimNames.Role,
                };
                options.Events = new JwtBearerEvents
                {
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        var message = context.AuthenticateFailure is SecurityTokenExpiredException
                            ? "El token expiró. Inicia sesión de nuevo."
                            : "Falta el token o no es válido. Envía 'Authorization: Bearer <token>'.";
                        return ApiErrorWriter.WriteAsync(context.HttpContext, StatusCodes.Status401Unauthorized, "UNAUTHORIZED", message);
                    },
                    OnForbidden = context => ApiErrorWriter.WriteAsync(context.HttpContext,
                        StatusCodes.Status403Forbidden, "FORBIDDEN", "Tu rol no tiene permiso para esta operación."),
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(AuthPolicies.AdminOrReviewer, policy => policy.RequireRole("ADMIN", "REVIEWER"));
        return services;
    }
}
