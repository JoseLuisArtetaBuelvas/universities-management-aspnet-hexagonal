using Microsoft.EntityFrameworkCore;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Ports.Out;
using UniversitiesManagement.Domain.ValueObjects;
using UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Config;
using UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Mappers;

namespace UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Adapters;

/// <summary>Implementa <see cref="IUserRepositoryPort"/> sobre PostgreSQL con EF Core.</summary>
public sealed class UserPostgreSqlAdapter(UniversitiesDbContext context) : IUserRepositoryPort
{
    public async Task<User> SaveAsync(User user, CancellationToken cancellationToken = default)
    {
        context.Users.Add(UserPersistenceMapper.ToEntity(user));
        await SaveChangesAsync(user.Email.Value, cancellationToken);
        return user;
    }

    public async Task<User> UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        var entity = await context.Users.FirstOrDefaultAsync(u => u.Id == user.Id, cancellationToken)
            ?? throw new UserNotFoundException(user.Id);
        UserPersistenceMapper.CopyToEntity(user, entity);
        await SaveChangesAsync(user.Email.Value, cancellationToken);
        return user;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Users.Where(u => u.Id == id).ExecuteDeleteAsync(cancellationToken);

    public async Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        return entity is null ? null : UserPersistenceMapper.ToModel(entity);
    }

    public async Task<User?> FindByEmailAsync(EmailAddress email, CancellationToken cancellationToken = default)
    {
        var entity = await context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email.Value, cancellationToken);
        return entity is null ? null : UserPersistenceMapper.ToModel(entity);
    }

    public async Task<IReadOnlyList<User>> FindAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await context.Users.AsNoTracking().OrderBy(u => u.Name).ToListAsync(cancellationToken);
        return entities.Select(UserPersistenceMapper.ToModel).ToList();
    }

    private async Task SaveChangesAsync(string email, CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (UniqueViolation.Matches(exception))
        {
            throw new UserAlreadyExistsException(email);
        }
    }
}
