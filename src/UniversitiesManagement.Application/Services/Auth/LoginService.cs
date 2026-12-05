using UniversitiesManagement.Application.Dtos.Commands;
using UniversitiesManagement.Application.Dtos.Response;
using UniversitiesManagement.Application.Mappers;
using UniversitiesManagement.Application.Ports.In;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.Ports.Out;
using UniversitiesManagement.Domain.ValueObjects;

namespace UniversitiesManagement.Application.Services.Auth;

/// <summary>Verifica las credenciales y emite el JWT.</summary>
public sealed class LoginService(
    IUserRepositoryPort users, IPasswordHasherPort hasher, ITokenGeneratorPort tokens) : ILoginUseCase
{
    public async Task<LoginResponse> ExecuteAsync(LoginCommand command, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Email) || string.IsNullOrEmpty(command.Password))
        {
            throw new InvalidCredentialsException();
        }

        var user = await users.FindByEmailAsync(new EmailAddress(command.Email), cancellationToken);
        if (user is null || !hasher.Verify(command.Password, user.Password) || !user.CanLogIn)
        {
            throw new InvalidCredentialsException();
        }

        return UserApplicationMapper.ToLoginResponse(user, tokens.Generate(user));
    }
}
