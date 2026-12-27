using AHutak.Rbac.Core.Abstractions.Entities;

namespace AHutak.Rbac.Core.Abstractions.Services;

public interface IPermissionsRepository<TPermission> where TPermission : Permission
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);
}
