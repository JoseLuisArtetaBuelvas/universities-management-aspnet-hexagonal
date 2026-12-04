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

/// <summary>
/// Cada usuario edita su nombre, correo y clave. Cambiar rol o estado es exclusivo de un ADMIN
/// sobre otra cuenta.
/// </summary>
public sealed class UpdateUserService(IUserRepositoryPort users, IPasswordHasherPort hasher, IClockPort clock)
    : IUpdateUserUseCase
{
    public async Task<UserResponse> ExecuteAsync(UpdateUserCommand command, Actor actor, CancellationToken cancellationToken = default)
    {
        AccessPolicy.EnsureCanUpdateUser(actor, command.Id);
        var user = await users.FindByIdAsync(command.Id, cancellationToken) ?? throw new UserNotFoundException(command.Id);
        var now = clock.UtcNow;

        var name = new PersonName(command.Name);
        var email = new EmailAddress(command.Email, "email", UserConstants.EmailMaxLength);
        var sameEmail = await users.FindByEmailAsync(email, cancellationToken);
        if (sameEmail is not null && sameEmail.Id != user.Id)
        {
            throw new UserAlreadyExistsException(email.Value);
        }
        user.UpdateProfile(name, email, now);

        if (!string.IsNullOrEmpty(command.Password))
        {
            user.ChangePassword(hasher.Hash(new PlainPassword(command.Password)), now);
        }

        ApplyRoleAndStatus(command, actor, user, now);
        return UserApplicationMapper.ToResponse(await users.UpdateAsync(user, cancellationToken));
    }

    private static void ApplyRoleAndStatus(UpdateUserCommand command, Actor actor, User user, DateTime now)
    {
        var role = string.IsNullOrWhiteSpace(command.Role) ? user.Role : EnumParser.Parse<UserRole>(command.Role, "rol");
        var status = string.IsNullOrWhiteSpace(command.Status) ? user.Status : EnumParser.Parse<UserStatus>(command.Status, "estado");
        if (role == user.Role && status == user.Status)
        {
            return;
        }
        AccessPolicy.EnsureCanChangeRoleOrStatus(actor, user.Id);
        user.ChangeRole(role, now);
        user.ChangeStatus(status, now);
    }
}
