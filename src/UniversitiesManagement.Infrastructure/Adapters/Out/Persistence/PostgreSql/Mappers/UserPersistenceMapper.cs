using UniversitiesManagement.Domain.Constants;
using UniversitiesManagement.Domain.Enums;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.ValueObjects;
using UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Dtos;

namespace UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Mappers;

/// <summary>Convierte entre el modelo User y la fila de la tabla users.</summary>
public static class UserPersistenceMapper
{
    public static UserEntity ToEntity(User user)
    {
        var entity = new UserEntity { Id = user.Id, CreatedAt = user.CreatedAt };
        CopyToEntity(user, entity);
        return entity;
    }

    public static void CopyToEntity(User user, UserEntity entity)
    {
        entity.Name = user.Name.Value;
        entity.Email = user.Email.Value;
        entity.PasswordHash = user.Password.Value;
        entity.Role = user.Role.ToString();
        entity.Status = user.Status.ToString();
        entity.UpdatedAt = user.UpdatedAt;
    }

    public static User ToModel(UserEntity entity) => User.Restore(
        entity.Id,
        new PersonName(entity.Name),
        new EmailAddress(entity.Email, "email", UserConstants.EmailMaxLength),
        new PasswordHash(entity.PasswordHash),
        Enum.Parse<UserRole>(entity.Role),
        Enum.Parse<UserStatus>(entity.Status),
        DateTime.SpecifyKind(entity.CreatedAt, DateTimeKind.Utc),
        DateTime.SpecifyKind(entity.UpdatedAt, DateTimeKind.Utc));
}
