using AHutak.Rbac.Core.Abstractions.Entities;
using AHutak.Rbac.Core.Abstractions.Entities.UserAggregate;

namespace AHutak.Rbac.Core.Abstractions.Services;

public interface IRolesRepository<TRole> where TRole : Role
{
    Task<TRole?> GetAggregateAsync(Guid id, CancellationToken cancellationToken);

    Task AddAsync(TRole role, CancellationToken cancellationToken);

    Task UpdateAsync(TRole role, CancellationToken cancellationToken);

    Task DeleteAsync(TRole role, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);

    Task<List<TUser>> GetAssignedUsersAsync<TUser>(Guid roleId, CancellationToken cancellationToken)
        where TUser : User;

    Task<List<TRole>> GetAssignedRolesAsync(Guid userId, CancellationToken cancellationToken);

    Task<List<TPermission>> GetRolePermissionsAsync<TPermission>(Guid roleId, CancellationToken cancellationToken)
        where TPermission : Permission;

    Task<List<TPermission>> GetUserPermissionsAsync<TPermission>(Guid userId, CancellationToken cancellationToken)
        where TPermission : Permission;

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
