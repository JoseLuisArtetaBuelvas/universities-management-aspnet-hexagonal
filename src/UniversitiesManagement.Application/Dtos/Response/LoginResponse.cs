namespace UniversitiesManagement.Application.Dtos.Response;

/// <summary>Resultado de un inicio de sesión válido.</summary>
public sealed record LoginResponse(string AccessToken, string TokenType, DateTime ExpiresAt, UserResponse User);
