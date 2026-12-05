using UniversitiesManagement.Application.Dtos.Commands;
using UniversitiesManagement.Application.Dtos.Response;
using UniversitiesManagement.Application.Mappers;
using UniversitiesManagement.Application.Ports.In;
using UniversitiesManagement.Domain.Constants;
using UniversitiesManagement.Domain.Enums;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Ports.Out;
using UniversitiesManagement.Domain.ValueObjects;

namespace UniversitiesManagement.Application.Services.Auth;

/// <summary>Registro público. El rol se fija en MEMBER: nadie puede auto-asignarse ADMIN.</summary>
public sealed class RegisterUserService(IUserRepositoryPort users, IPasswordHasherPort hasher, IClockPort clock)
    : IRegisterUserUseCase
{
    public async Task<UserResponse> ExecuteAsync(RegisterUserCommand command, CancellationToken cancellationToken = default)
    {
        var name = new PersonName(command.Name);
        var email = new EmailAddress(command.Email, "email", UserConstants.EmailMaxLength);
        var password = new PlainPassword(command.Password);

        if (await users.FindByEmailAsync(email, cancellationToken) is not null)
        {
            throw new UserAlreadyExistsException(email.Value);
        }

        var user = User.Create(name, email, hasher.Hash(password), UserRole.MEMBER, clock.UtcNow);
        return UserApplicationMapper.ToResponse(await users.SaveAsync(user, cancellationToken));
    }
}
