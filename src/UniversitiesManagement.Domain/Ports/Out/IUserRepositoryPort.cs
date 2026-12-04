using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.ValueObjects;

namespace UniversitiesManagement.Domain.Ports.Out;

/// <summary>Puerto de salida para guardar y consultar usuarios.</summary>
public interface IUserRepositoryPort
{
    Task<User> SaveAsync(User user, CancellationToken cancellationToken = default);
    Task<User> UpdateAsync(User user, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> FindByEmailAsync(EmailAddress email, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<User>> FindAllAsync(CancellationToken cancellationToken = default);
}
