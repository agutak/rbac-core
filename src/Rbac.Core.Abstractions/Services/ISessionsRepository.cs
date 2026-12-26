using AHutak.Rbac.Core.Abstractions.Entities;

namespace AHutak.Rbac.Core.Abstractions.Services;

public interface ISessionsRepository<TSession> where TSession : RbacSession
{
    Task AddAsync(TSession rbacSession, CancellationToken cancellationToken);

    Task UpdateAsync(TSession rbacSession, CancellationToken cancellationToken);

    Task DeleteAsync(TSession rbacSession, CancellationToken cancellationToken);

    Task<TSession?> GetAggregateAsync(Guid id, CancellationToken cancellationToken);

    Task<List<TSession>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task DeleteByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<List<TPermission>> GetSessionPermissionsAsync<TPermission>(Guid id, CancellationToken cancellationToken);

    Task<List<TRole>> GetSessionRolesAsync<TRole>(Guid id, CancellationToken cancellationToken);
}
