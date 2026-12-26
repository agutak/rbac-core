using AHutak.Rbac.Core.Abstractions.Entities;

namespace AHutak.Rbac.Core.Abstractions.Services;

public interface IPermissionsRepository<TPermission> where TPermission : Permission
{
    Task<TPermission?> GetAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(TPermission permission, CancellationToken cancellationToken);
    Task UpdateAsync(TPermission permission, CancellationToken cancellationToken);
    Task DeleteAsync(TPermission permission, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
