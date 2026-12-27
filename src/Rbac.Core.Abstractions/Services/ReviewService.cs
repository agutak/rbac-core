using AHutak.Rbac.Core.Abstractions.Entities;
using AHutak.Rbac.Core.Abstractions.Entities.UserAggregate;

namespace AHutak.Rbac.Core.Abstractions.Services;

public class ReviewService : ReviewService<Role, SimplePermission, User, BaseRbacOperation, RbacSession>, IBaseReviewService
{
    public ReviewService(
        IRolesRepository<Role> rolesRepository,
        ISessionsRepository<RbacSession> sessionsRepository)
        : base(rolesRepository, sessionsRepository)
    {
    }
}

public class ReviewService<TRole, TPermission, TUser, TOperation, TSession>
    : IReviewService<TRole, TPermission, TUser, TOperation>
    where TRole : Role
    where TPermission : Permission
    where TUser : User
    where TOperation : IRbacOperation
    where TSession : RbacSession
{
    private readonly IRolesRepository<TRole> _rolesRepository;
    private readonly ISessionsRepository<TSession> _sessionsRepository;

    public ReviewService(
        IRolesRepository<TRole> rolesRepository,
        ISessionsRepository<TSession> sessionsRepository)
    {
        _rolesRepository = rolesRepository;
        _sessionsRepository = sessionsRepository;
    }

    public async Task<List<TUser>> GetAssignedUsersAsync(Guid roleId, CancellationToken cancellationToken)
    {
        return await _rolesRepository
            .GetAssignedUsersAsync<TUser>(roleId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<List<TRole>> GetAssignedRolesAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _rolesRepository
            .GetAssignedRolesAsync(userId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<List<TPermission>> GetRolePermissionsAsync(Guid roleId, CancellationToken cancellationToken)
    {
        return await _rolesRepository
            .GetRolePermissionsAsync<TPermission>(roleId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<List<TPermission>> GetUserPermissionsAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _rolesRepository
            .GetUserPermissionsAsync<TPermission>(userId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<List<TRole>> GetSessionRolesAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        return await _sessionsRepository
            .GetSessionRolesAsync<TRole>(sessionId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<List<TPermission>> GetSessionPermissionsAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        return await _sessionsRepository
            .GetSessionPermissionsAsync<TRole, TPermission>(sessionId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<List<TOperation>> GetRoleOperationsOnObjectAsync(Guid roleId, Guid objectId, CancellationToken cancellationToken)
    {
        return [];
    }

    public async Task<List<TOperation>> GetUserOperationsOnObjectAsync(Guid roleId, Guid objectId, CancellationToken cancellationToken)
    {
        return [];
    }
}
