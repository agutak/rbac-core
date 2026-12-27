using AHutak.Rbac.Core.Abstractions.Entities;
using AHutak.Rbac.Core.Abstractions.Entities.UserAggregate;

namespace AHutak.Rbac.Core.Abstractions.Services;

public interface IBaseAdministrativeService : IAdministrativeService<Role, User, RbacSession>
{

}

public interface IAdministrativeService<TRole, TUser, TSession>
    where TRole : Role
    where TUser : User
    where TSession : RbacSession
{
    Task AddUserAsync(TUser user, CancellationToken cancellationToken);
    Task<bool> DeleteUserAsync(Guid userId, CancellationToken cancellationToken);
    Task AddRoleAsync(TRole role, CancellationToken cancellationToken);
    Task<bool> DeleteRoleAsync(Guid roleId, CancellationToken cancellationToken);
    Task<bool> AssignRoleAsync(Guid roleId, Guid userId, CancellationToken cancellationToken);
    Task<bool> DeassignRoleAsync(Guid roleId, Guid userId, CancellationToken cancellationToken);
    Task<bool> GrantPermissionAsync(Guid permissionId, Guid roleId, CancellationToken cancellationToken);
    Task<bool> RevokePermissionAsync(Guid permissionId, Guid roleId, CancellationToken cancellationToken);
    Task CreateSessionAsync(TSession rbacSession, CancellationToken cancellationToken);
    Task<bool> DeleteSessionAsync(Guid sessionId, Guid userId, CancellationToken cancellationToken);
    Task<bool> AddActiveRoleAsync(Guid sessionId, Guid userId, TRole role, CancellationToken cancellationToken);
    Task<bool> DropActiveRoleAsync(Guid sessionId, Guid userId, TRole role, CancellationToken cancellationToken);
    Task<bool> CheckAccessAsync(Guid sessionId, Guid operationId, Guid objectId, CancellationToken cancellationToken);
}
