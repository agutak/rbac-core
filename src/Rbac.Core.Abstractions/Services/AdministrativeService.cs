using AHutak.Rbac.Core.Abstractions.Entities;
using AHutak.Rbac.Core.Abstractions.Entities.UserAggregate;

namespace AHutak.Rbac.Core.Abstractions.Services;

public class AdministrativeService : AdministrativeService<Role, User, SimplePermission, RbacSession>, IBaseAdministrativeService
{
    public AdministrativeService(
        IRolesRepository<Role> rolesRepository,
        IUsersRepository<User> usersRepository,
        IPermissionsRepository<SimplePermission> permissionsRepository,
        ISessionsRepository<RbacSession> sessionsRepository)
        : base(rolesRepository, usersRepository, permissionsRepository, sessionsRepository)
    {
    }
}

public class AdministrativeService<TRole, TUser, TPermission, TSession> : IAdministrativeService<TRole, TUser, TSession>
    where TRole : Role
    where TUser : User
    where TPermission : Permission
    where TSession : RbacSession
{
    private readonly IRolesRepository<TRole> _rolesRepository;
    private readonly IUsersRepository<TUser> _usersRepository;
    private readonly IPermissionsRepository<TPermission> _permissionsRepository;
    private readonly ISessionsRepository<TSession> _sessionsRepository;

    public AdministrativeService(
        IRolesRepository<TRole> rolesRepository,
        IUsersRepository<TUser> usersRepository,
        IPermissionsRepository<TPermission> permissionsRepository,
        ISessionsRepository<TSession> sessionsRepository)
    {
        _rolesRepository = rolesRepository;
        _usersRepository = usersRepository;
        _permissionsRepository = permissionsRepository;
        _sessionsRepository = sessionsRepository;
    }

    public async Task AddUserAsync(TUser user, CancellationToken cancellationToken)
    {
        await _usersRepository
            .AddAsync(user, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<bool> DeleteUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await _usersRepository
            .GetAggregateAsync(userId, cancellationToken)
            .ConfigureAwait(false);

        if (user is null)
            return false;

        user.DeassignAllRoles();

        await _usersRepository
            .DeleteAsync(user, cancellationToken)
            .ConfigureAwait(false);

        var sessions = await _sessionsRepository
            .GetByUserIdAsync(userId, cancellationToken)
            .ConfigureAwait(false);

        await _sessionsRepository
            .DeleteRangeAsync(sessions, cancellationToken)
            .ConfigureAwait(false);

        return true;
    }

    public async Task AddRoleAsync(TRole role, CancellationToken cancellationToken)
    {
        await _rolesRepository
            .AddAsync(role, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<bool> DeleteRoleAsync(Guid roleId, CancellationToken cancellationToken)
    {
        var role = await _rolesRepository
            .GetAggregateAsync(roleId, cancellationToken)
            .ConfigureAwait(false);

        if (role is null)
            return false;

        role.RevokeAllPermissions();

        await _rolesRepository
            .DeleteAsync(role, cancellationToken)
            .ConfigureAwait(false);

        return true;
    }

    public async Task<bool> AssignRoleAsync(Guid roleId, Guid userId, CancellationToken cancellationToken)
    {
        var roleExists = await _rolesRepository
            .ExistsAsync(roleId, cancellationToken)
            .ConfigureAwait(false);

        if (!roleExists)
            return false;

        var user = await _usersRepository
            .GetAggregateAsync(userId, cancellationToken)
            .ConfigureAwait(false);

        if (user is null)
            return false;

        user.AssignRole(roleId);

        await _usersRepository
            .UpdateAsync(user, cancellationToken)
            .ConfigureAwait(false);

        return true;
    }

    public async Task<bool> DeassignRoleAsync(Guid roleId, Guid userId, CancellationToken cancellationToken)
    {
        var user = await _usersRepository
            .GetAggregateAsync(userId, cancellationToken)
            .ConfigureAwait(false);

        if (user is null)
            return false;

        user.DeassignRole(roleId);

        await _usersRepository
            .UpdateAsync(user, cancellationToken)
            .ConfigureAwait(false);

        return true;
    }

    public async Task<bool> GrantPermissionAsync(Guid permissionId, Guid roleId, CancellationToken cancellationToken)
    {
        var permissionExists = await _permissionsRepository
            .ExistsAsync(permissionId, cancellationToken)
            .ConfigureAwait(false);

        if (!permissionExists)
            return false;

        var role = await _rolesRepository
            .GetAggregateAsync(roleId, cancellationToken)
            .ConfigureAwait(false);

        if (role is null)
            return false;

        role.GrantPermission(permissionId);

        await _rolesRepository
            .UpdateAsync(role, cancellationToken)
            .ConfigureAwait(false);

        return true;
    }

    public async Task<bool> RevokePermissionAsync(Guid permissionId, Guid roleId, CancellationToken cancellationToken)
    {
        var role = await _rolesRepository
            .GetAggregateAsync(roleId, cancellationToken)
            .ConfigureAwait(false);

        if (role is null)
            return false;

        role.RevokePermission(permissionId);

        await _rolesRepository
            .UpdateAsync(role, cancellationToken)
            .ConfigureAwait(false);

        return true;
    }

    public async Task CreateSessionAsync(TSession rbacSession, CancellationToken cancellationToken)
    {
        await _sessionsRepository
            .AddAsync(rbacSession, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<bool> DeleteSessionAsync(Guid sessionId, Guid userId, CancellationToken cancellationToken)
    {
        var rbacSession = await _sessionsRepository
            .GetAggregateAsync(sessionId, cancellationToken)
            .ConfigureAwait(false);

        if (rbacSession is null || rbacSession.UserId != userId)
            return false;

        await _sessionsRepository
            .DeleteAsync(rbacSession, cancellationToken)
            .ConfigureAwait(false);

        return true;
    }

    public async Task<bool> AddActiveRoleAsync(Guid sessionId, Guid userId, TRole role, CancellationToken cancellationToken)
    {
        var roleExists = await _rolesRepository
            .ExistsAsync(role.Id, cancellationToken)
            .ConfigureAwait(false);

        if (!roleExists)
            return false;

        var rbacSession = await _sessionsRepository
            .GetAggregateAsync(sessionId, cancellationToken)
            .ConfigureAwait(false);

        if (rbacSession is null || rbacSession.UserId != userId)
            return false;

        var userHasRole = await _usersRepository
            .UserHasRoleAsync(userId, role.Id, cancellationToken)
            .ConfigureAwait(false);

        if (!userHasRole)
            return false;

        rbacSession.AddActiveRole(role.Id);

        await _sessionsRepository
            .UpdateAsync(rbacSession, cancellationToken)
            .ConfigureAwait(false);

        return true;
    }

    public async Task<bool> DropActiveRoleAsync(Guid sessionId, Guid userId, TRole role, CancellationToken cancellationToken)
    {
        var rbacSession = await _sessionsRepository
            .GetAggregateAsync(sessionId, cancellationToken)
            .ConfigureAwait(false);

        if (rbacSession is null || rbacSession.UserId != userId)
            return false;

        rbacSession.DropActiveRole(role.Id);

        await _sessionsRepository
            .UpdateAsync(rbacSession, cancellationToken)
            .ConfigureAwait(false);

        return true;
    }

    public async Task<bool> CheckAccessAsync(Guid sessionId, Guid operationId, Guid objectId, CancellationToken cancellationToken)
    {
        var sessionPermissions = await _sessionsRepository
            .GetSessionPermissionsAsync<TRole, TPermission>(sessionId, cancellationToken)
            .ConfigureAwait(false);

        foreach (var permission in sessionPermissions)
        {
            if (permission is OperationPermission typedPermission1)
            {
                if (typedPermission1.OperationId == operationId)
                    return true;
            }
            else if (permission is OperationOnObjectPermission typedPermission2)
            {
                if (typedPermission2.OperationId == operationId && typedPermission2.ObjectId == objectId)
                    return true;
            }
            else if (permission is OperationOnObjectsPermission typedPermission3)
            {
                if (typedPermission3.OperationId == operationId && typedPermission3.Objects.Any(x => x.Id == objectId))
                    return true;
            }
            else if (permission is OperationsOnObjectPermission typedPermission4)
            {
                if (typedPermission4.ObjectId == objectId && typedPermission4.Operations.Any(x => x.Id == operationId))
                    return true;
            }
            else if (permission is OperationsOnObjectsPermission typedPermission5)
            {
                if (typedPermission5.OperationsOnObjects.Any(x => x.OperationId == operationId && x.ObjectId == objectId))
                    return true;
            }
            else
            {
                // If TPermission is not the expected type, you may want to handle this case appropriately.
                // For now, we will skip this permission.
                continue;
            }
        }

        return false;
    }
}
