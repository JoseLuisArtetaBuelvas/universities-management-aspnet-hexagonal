using System.Reflection;
using Microsoft.OpenApi;

namespace UniversitiesManagement.Api.Config;

/// <summary>Documentación Swagger/OpenAPI con el esquema Bearer para enviar el JWT.</summary>
public static class SwaggerSetup
{
    private const string BearerScheme = "Bearer";

    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "API Gestión de Universidades",
                Version = "v1",
                Description =
                    "Ejercicio 2 (Universidad) — ASP.NET Core con arquitectura hexagonal.\n\n" +
                    "**Cómo enviar el JWT:** llama a `POST /api/v1/auth/login`, copia `accessToken`, pulsa " +
                    "**Authorize** y pega solo el token. Cada petición protegida viaja con " +
                    "`Authorization: Bearer <token>`.\n\n" +
                    "**Roles:** ADMIN gestiona usuarios y universidades; REVIEWER consulta usuarios y " +
                    "universidades; MEMBER consulta universidades y edita solo su cuenta.",
            });

            options.AddSecurityDefinition(BearerScheme, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Pega el accessToken obtenido en /api/v1/auth/login (sin la palabra Bearer).",
            });
            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(BearerScheme, document)] = [],
            });

            var xmlFile = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
            if (File.Exists(xmlFile))
            {
                options.IncludeXmlComments(xmlFile);
            }
        });
        return services;
    }

    public static WebApplication UseSwaggerDocumentation(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Universidades v1");
            options.DocumentTitle = "API Gestión de Universidades";
            options.EnablePersistAuthorization();
        });
        return app;
    }
}
