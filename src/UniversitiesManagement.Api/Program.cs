using UniversitiesManagement.Api.Config;
using UniversitiesManagement.Api.EntryPoints.Rest.Errors;
using UniversitiesManagement.Api.EntryPoints.Rest.Security;
using UniversitiesManagement.Application;
using UniversitiesManagement.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Render indica el puerto con la variable PORT.
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddJwtAuthentication()
    .AddSwaggerDocumentation()
    .AddExceptionHandler<GlobalExceptionHandler>()
    .AddProblemDetails()
    .AddCors(options => options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    // JSON mal formado o tipos incorrectos: mismo formato de error que el resto de la API.
    options.InvalidModelStateResponseFactory = context =>
    {
        // Los errores de deserialización vienen con clave "$.campo"; se priorizan sobre el genérico.
        var invalid = context.ModelState
            .Where(pair => pair.Value?.Errors.Count > 0)
            .OrderByDescending(pair => pair.Key.StartsWith('$'))
            .Select(pair => pair.Key.TrimStart('$', '.'))
            .FirstOrDefault();
        var message = string.IsNullOrEmpty(invalid) || invalid == "request"
            ? "El cuerpo de la petición falta o no es un JSON válido."
            : $"El campo '{invalid}' tiene un tipo o formato inválido.";
        var body = new ApiErrorResponse(StatusCodes.Status400BadRequest, "BAD_REQUEST", message,
            invalid == "request" ? null : invalid, context.HttpContext.Request.Path, DateTime.UtcNow);
        return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(body);
    };
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors();
app.UseSwaggerDocumentation();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
app.MapGet("/health", () => Results.Ok(new { status = "UP" })).ExcludeFromDescription();
app.MapControllers();

if (!app.Environment.IsEnvironment("Testing"))
{
    await app.Services.InitializeDatabaseAsync();
}

app.Run();

/// <summary>Punto de entrada; parcial y público para las pruebas de integración.</summary>
public partial class Program;
