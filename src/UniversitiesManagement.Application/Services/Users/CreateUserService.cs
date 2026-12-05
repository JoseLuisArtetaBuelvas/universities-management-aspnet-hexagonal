using UniversitiesManagement.Application.Dtos.Commands;
using UniversitiesManagement.Application.Dtos.Response;
using UniversitiesManagement.Application.Mappers;
using UniversitiesManagement.Application.Ports.In;
using UniversitiesManagement.Domain.Constants;
using UniversitiesManagement.Domain.Enums;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Policies;
using UniversitiesManagement.Domain.Ports.Out;
using UniversitiesManagement.Domain.ValueObjects;

namespace UniversitiesManagement.Application.Services.Users;

/// <summary>Un ADMIN crea usuarios con cualquier rol.</summary>
public sealed class CreateUserService(IUserRepositoryPort users, IPasswordHasherPort hasher, IClockPort clock)
    : ICreateUserUseCase
{
    public async Task<UserResponse> ExecuteAsync(CreateUserCommand command, Actor actor, CancellationToken cancellationToken = default)
    {
        AccessPolicy.EnsureCanCreateUsers(actor);
        var name = new PersonName(command.Name);
        var email = new EmailAddress(command.Email, "email", UserConstants.EmailMaxLength);
        var password = new PlainPassword(command.Password);
        var role = EnumParser.Parse<UserRole>(command.Role, "rol");

        if (await users.FindByEmailAsync(email, cancellationToken) is not null)
        {
            throw new UserAlreadyExistsException(email.Value);
        }

        var user = User.Create(name, email, hasher.Hash(password), role, clock.UtcNow);
        return UserApplicationMapper.ToResponse(await users.SaveAsync(user, cancellationToken));
    }
}
