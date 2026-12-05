using UniversitiesManagement.Domain.Enums;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.Models;

namespace UniversitiesManagement.Domain.Policies;

/// <summary>
/// Permisos del caso. Los controladores filtran por rol con [Authorize]; estas reglas, además,
/// tienen en cuenta a quién afecta la operación (por ejemplo, un MEMBER solo edita su cuenta y un
/// ADMIN no puede eliminarse a sí mismo).
/// </summary>
public static class AccessPolicy
{
    public static void EnsureCanManageUniversities(Actor actor)
    {
        if (!actor.IsAdmin)
        {
            throw new ForbiddenOperationException("Solo un ADMIN puede crear, modificar o eliminar universidades.");
        }
    }

    public static void EnsureCanListUsers(Actor actor)
    {
        if (actor.Role is not (UserRole.ADMIN or UserRole.REVIEWER))
        {
            throw new ForbiddenOperationException("Solo ADMIN o REVIEWER pueden listar usuarios.");
        }
    }

    public static void EnsureCanReadUser(Actor actor, Guid targetUserId)
    {
        if (actor.Role is UserRole.ADMIN or UserRole.REVIEWER || actor.Is(targetUserId))
        {
            return;
        }
        throw new ForbiddenOperationException("Solo puedes consultar tu propia cuenta.");
    }

    public static void EnsureCanCreateUsers(Actor actor)
    {
        if (!actor.IsAdmin)
        {
            throw new ForbiddenOperationException("Solo un ADMIN puede crear usuarios con rol.");
        }
    }

    public static void EnsureCanUpdateUser(Actor actor, Guid targetUserId)
    {
        if (!actor.IsAdmin && !actor.Is(targetUserId))
        {
            throw new ForbiddenOperationException("Solo puedes modificar tu propia cuenta.");
        }
    }

    public static void EnsureCanChangeRoleOrStatus(Actor actor, Guid targetUserId)
    {
        if (!actor.IsAdmin)
        {
            throw new ForbiddenOperationException("Solo un ADMIN puede cambiar el rol o el estado de un usuario.");
        }
        if (actor.Is(targetUserId))
        {
            throw new ForbiddenOperationException("Un ADMIN no puede cambiar su propio rol ni su estado.");
        }
    }

    public static void EnsureCanDeleteUser(Actor actor, Guid targetUserId)
    {
        if (!actor.IsAdmin)
        {
            throw new ForbiddenOperationException("Solo un ADMIN puede eliminar usuarios.");
        }
        if (actor.Is(targetUserId))
        {
            throw new ForbiddenOperationException("Un ADMIN no puede eliminar su propia cuenta.");
        }
    }
}
