using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Ports.Out;
using UniversitiesManagement.Domain.ValueObjects;

namespace UniversitiesManagement.Tests.Fakes;

public sealed class InMemoryUserRepository : IUserRepositoryPort
{
    private readonly Dictionary<Guid, User> _items = new();
    private readonly Lock _lock = new();

    public Task<User> SaveAsync(User user, CancellationToken cancellationToken = default)
    {
        lock (_lock) { _items[user.Id] = user; }
        return Task.FromResult(user);
    }

    public Task<User> UpdateAsync(User user, CancellationToken cancellationToken = default) => SaveAsync(user, cancellationToken);

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        lock (_lock) { _items.Remove(id); }
        return Task.CompletedTask;
    }

    public Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        lock (_lock) { return Task.FromResult(_items.GetValueOrDefault(id)); }
    }

    public Task<User?> FindByEmailAsync(EmailAddress email, CancellationToken cancellationToken = default)
    {
        lock (_lock) { return Task.FromResult(_items.Values.FirstOrDefault(u => u.Email == email)); }
    }

    public Task<IReadOnlyList<User>> FindAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_lock) { return Task.FromResult<IReadOnlyList<User>>(_items.Values.OrderBy(u => u.Name.Value).ToList()); }
    }
}
