using AHutak.Rbac.Core.Abstractions.Entities;

namespace AHutak.Rbac.Core.Abstractions.Services;

public interface ISessionsRepository<TSession> where TSession : RbacSession
{
    Task AddAsync(TSession rbacSession, CancellationToken cancellationToken);

    Task UpdateAsync(TSession rbacSession, CancellationToken cancellationToken);

    Task DeleteAsync(TSession rbacSession, CancellationToken cancellationToken);

    Task DeleteRangeAsync(List<TSession> rbacSessions, CancellationToken cancellationToken);

    Task<TSession?> GetAggregateAsync(Guid id, CancellationToken cancellationToken);

    Task<List<TSession>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<List<TPermission>> GetSessionPermissionsAsync<TRole, TPermission>(Guid id, CancellationToken cancellationToken)
        where TRole : Role
        where TPermission : Permission;

    Task<List<TRole>> GetSessionRolesAsync<TRole>(Guid id, CancellationToken cancellationToken)
        where TRole : Role;
}
