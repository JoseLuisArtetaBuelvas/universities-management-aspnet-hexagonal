using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.ValueObjects;

namespace UniversitiesManagement.Domain.Ports.Out;

/// <summary>Puerto de salida para guardar y consultar universidades. Lo implementa un adaptador de persistencia.</summary>
public interface IUniversityRepositoryPort
{
    Task<University> SaveAsync(University university, CancellationToken cancellationToken = default);
    Task<University> UpdateAsync(University university, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<University?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<University?> FindByNameAsync(UniversityName name, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<University>> FindAllAsync(UniversityFilter filter, CancellationToken cancellationToken = default);
}
