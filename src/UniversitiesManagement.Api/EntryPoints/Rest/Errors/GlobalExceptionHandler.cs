using Microsoft.AspNetCore.Diagnostics;
using UniversitiesManagement.Domain.Exceptions;

namespace UniversitiesManagement.Api.EntryPoints.Rest.Errors;

/// <summary>
/// Traduce las excepciones del dominio a códigos HTTP. Los controladores no tienen try/catch:
/// todo error llega aquí.
/// </summary>
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var (status, error, message, field) = exception switch
        {
            InvalidValueException invalid => (StatusCodes.Status400BadRequest, invalid.Code, invalid.Message, invalid.Field),
            InvalidCredentialsException credentials => (StatusCodes.Status401Unauthorized, credentials.Code, credentials.Message, null),
            ForbiddenOperationException forbidden => (StatusCodes.Status403Forbidden, forbidden.Code, forbidden.Message, null),
            UniversityNotFoundException or UserNotFoundException => (StatusCodes.Status404NotFound, ((DomainException)exception).Code, exception.Message, null),
            UniversityAlreadyExistsException or UserAlreadyExistsException => (StatusCodes.Status409Conflict, ((DomainException)exception).Code, exception.Message, null),
            DomainException domain => (StatusCodes.Status422UnprocessableEntity, domain.Code, domain.Message, null),
            BadHttpRequestException badRequest => (StatusCodes.Status400BadRequest, "BAD_REQUEST", badRequest.Message, null),
            _ => (StatusCodes.Status500InternalServerError, "INTERNAL_ERROR", "Ocurrió un error inesperado.", (string?)null),
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Error no controlado en {Path}", context.Request.Path);
        }

        await ApiErrorWriter.WriteAsync(context, status, error, message, field);
        return true;
    }
}
