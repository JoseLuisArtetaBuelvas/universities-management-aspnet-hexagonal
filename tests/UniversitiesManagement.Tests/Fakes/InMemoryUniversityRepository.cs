using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Ports.Out;
using UniversitiesManagement.Domain.ValueObjects;

namespace UniversitiesManagement.Tests.Fakes;

/// <summary>Adaptador de prueba: implementa el puerto de salida en memoria.</summary>
public sealed class InMemoryUniversityRepository : IUniversityRepositoryPort
{
    private readonly Dictionary<Guid, University> _items = new();
    private readonly Lock _lock = new();

    public Task<University> SaveAsync(University university, CancellationToken cancellationToken = default)
    {
        lock (_lock) { _items[university.Id] = university; }
        return Task.FromResult(university);
    }

    public Task<University> UpdateAsync(University university, CancellationToken cancellationToken = default) =>
        SaveAsync(university, cancellationToken);

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        lock (_lock) { _items.Remove(id); }
        return Task.CompletedTask;
    }

    public Task<University?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        lock (_lock) { return Task.FromResult(_items.GetValueOrDefault(id)); }
    }

    public Task<University?> FindByNameAsync(UniversityName name, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_items.Values.FirstOrDefault(
                u => string.Equals(u.Name.Value, name.Value, StringComparison.OrdinalIgnoreCase)));
        }
    }

    public Task<IReadOnlyList<University>> FindAllAsync(UniversityFilter filter, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            IReadOnlyList<University> result = _items.Values
                .Where(u => filter.City is null || string.Equals(u.City.Value, filter.City, StringComparison.OrdinalIgnoreCase))
                .Where(u => filter.Category is null || u.Category == filter.Category)
                .OrderBy(u => u.Name.Value)
                .ToList();
            return Task.FromResult(result);
        }
    }
}
