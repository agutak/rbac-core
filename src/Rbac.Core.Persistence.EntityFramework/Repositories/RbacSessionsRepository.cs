using AHutak.Rbac.Core.Abstractions.Entities;
using AHutak.Rbac.Core.Abstractions.Services;
using Microsoft.EntityFrameworkCore;

namespace AHutak.Rbac.Core.Persistence.EntityFramework.Repositories;

public class RbacSessionsRepository : RbacSessionsRepository<RbacSession>
{
    public RbacSessionsRepository(RbacDbContext dbContext) : base(dbContext)
    {
    }
}

public class RbacSessionsRepository<TSession> : ISessionsRepository<TSession>
    where TSession : RbacSession
{
    private readonly RbacDbContext _dbContext;
    private readonly DbSet<TSession> _set;
    private readonly IQueryable<TSession> _readOnlySet;

    public RbacSessionsRepository(RbacDbContext dbContext)
    {
        _dbContext = dbContext;
        _set = dbContext.Set<TSession>();
        _readOnlySet = dbContext.Set<TSession>().AsNoTracking();
    }

    public virtual async Task AddAsync(TSession rbacSession, CancellationToken cancellationToken)
    {
        _set.Add(rbacSession);

        await _dbContext
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task UpdateAsync(TSession rbacSession, CancellationToken cancellationToken)
    {
        _set.Update(rbacSession);

        await _dbContext
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task DeleteAsync(TSession rbacSession, CancellationToken cancellationToken)
    {
        _set.Remove(rbacSession);

        await _dbContext
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task DeleteRangeAsync(List<TSession> rbacSessions, CancellationToken cancellationToken)
    {
        _set.RemoveRange(rbacSessions);

        await _dbContext
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task<TSession?> GetAggregateAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _set
            .Include(x => x.RbacSessionRoles)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task<List<TSession>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _set
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task<List<TPermission>> GetSessionPermissionsAsync<TRole, TPermission>(
        Guid id, CancellationToken cancellationToken)
        where TRole : Role
        where TPermission : Permission
    {
        return await _dbContext.Set<RbacSessionRole>()
            .AsNoTracking()
            .Where(x => x.SessionId == id)
            .Join(
                _dbContext.Set<TRole>(),
                sessionRole => sessionRole.RoleId,
                role => role.Id,
                (sessionRole, role) => role
            )
            .SelectMany(x => x.PermissionAssignments)
            .Join(
                _dbContext.Set<TPermission>(),
                permissionAssignment => permissionAssignment.PermissionId,
                permission => permission.Id,
                (permissionAssignment, permission) => permission
            )
            .OfType<TPermission>()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task<List<TRole>> GetSessionRolesAsync<TRole>(Guid id, CancellationToken cancellationToken)
        where TRole : Role
    {
        return await _dbContext.Set<RbacSessionRole>()
            .AsNoTracking()
            .Where(x => x.SessionId == id)
            .Join(
                _dbContext.Set<TRole>(),
                sessionRole => sessionRole.RoleId,
                role => role.Id,
                (sessionRole, role) => role
            )
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
