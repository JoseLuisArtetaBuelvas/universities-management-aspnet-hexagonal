using Microsoft.EntityFrameworkCore;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Ports.Out;
using UniversitiesManagement.Domain.ValueObjects;
using UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Config;
using UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Mappers;

namespace UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Adapters;

/// <summary>Implementa <see cref="IUniversityRepositoryPort"/> sobre PostgreSQL con EF Core.</summary>
public sealed class UniversityPostgreSqlAdapter(UniversitiesDbContext context) : IUniversityRepositoryPort
{
    public async Task<University> SaveAsync(University university, CancellationToken cancellationToken = default)
    {
        context.Universities.Add(UniversityPersistenceMapper.ToEntity(university));
        await SaveChangesAsync(university.Name.Value, cancellationToken);
        return university;
    }

    public async Task<University> UpdateAsync(University university, CancellationToken cancellationToken = default)
    {
        var entity = await context.Universities.FirstOrDefaultAsync(u => u.Id == university.Id, cancellationToken)
            ?? throw new UniversityNotFoundException(university.Id);
        UniversityPersistenceMapper.CopyToEntity(university, entity);
        await SaveChangesAsync(university.Name.Value, cancellationToken);
        return university;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Universities.Where(u => u.Id == id).ExecuteDeleteAsync(cancellationToken);

    public async Task<University?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Universities.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        return entity is null ? null : UniversityPersistenceMapper.ToModel(entity);
    }

    public async Task<University?> FindByNameAsync(UniversityName name, CancellationToken cancellationToken = default)
    {
        var lowered = name.Value.ToLower();
        var entity = await context.Universities.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Name.ToLower() == lowered, cancellationToken);
        return entity is null ? null : UniversityPersistenceMapper.ToModel(entity);
    }

    public async Task<IReadOnlyList<University>> FindAllAsync(UniversityFilter filter, CancellationToken cancellationToken = default)
    {
        var query = context.Universities.AsNoTracking();
        if (filter.City is not null)
        {
            var city = filter.City.ToLower();
            query = query.Where(u => u.City.ToLower() == city);
        }
        if (filter.Category is not null)
        {
            var category = filter.Category.Value.ToString();
            query = query.Where(u => u.Category == category);
        }
        var entities = await query.OrderBy(u => u.Name).ToListAsync(cancellationToken);
        return entities.Select(UniversityPersistenceMapper.ToModel).ToList();
    }

    private async Task SaveChangesAsync(string name, CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (UniqueViolation.Matches(exception))
        {
            throw new UniversityAlreadyExistsException(name);
        }
    }
}
