namespace UniversitiesManagement.Api.EntryPoints.Rest.Errors;

/// <summary>Escribe un <see cref="ApiErrorResponse"/> en la respuesta HTTP.</summary>
public static class ApiErrorWriter
{
    public static Task WriteAsync(HttpContext context, int status, string error, string message, string? field = null)
    {
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json; charset=utf-8";
        var body = new ApiErrorResponse(status, error, message, field, context.Request.Path, DateTime.UtcNow);
        return context.Response.WriteAsJsonAsync(body);
    }
}
