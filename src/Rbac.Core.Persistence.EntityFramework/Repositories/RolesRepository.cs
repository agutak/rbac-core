using AHutak.Rbac.Core.Abstractions.Entities;
using AHutak.Rbac.Core.Abstractions.Entities.UserAggregate;
using AHutak.Rbac.Core.Abstractions.Services;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace AHutak.Rbac.Core.Persistence.EntityFramework;

public class RolesRepository : RolesRepository<Role>
{
    public RolesRepository(RbacDbContext dbContext) : base(dbContext)
    {
    }
}

public class RolesRepository<TRole> : IRolesRepository<TRole> where TRole : Role
{
    private readonly RbacDbContext _dbContext;
    private readonly DbSet<TRole> _set;
    private readonly IQueryable<TRole> _readOnlySet;

    public RolesRepository(RbacDbContext dbContext)
    {
        _dbContext = dbContext;
        _set = dbContext.Set<TRole>();
        _readOnlySet = dbContext.Set<TRole>().AsNoTracking();
    }

    public virtual async Task AddAsync(TRole role, CancellationToken cancellationToken)
    {
        _set.Add(role);

        await _dbContext
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task UpdateAsync(TRole role, CancellationToken cancellationToken)
    {
        _set.Update(role);

        await _dbContext
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task DeleteAsync(TRole role, CancellationToken cancellationToken)
    {
        _set.Remove(role);

        await _dbContext
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task<TRole?> GetAggregateAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _set
            .Include(x => x.PermissionAssignments)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task<List<TRole>> GetAssignedRolesAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _dbContext.Set<RoleAssignment>()
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .Join(
                _readOnlySet,
                ra => ra.RoleId,
                r => r.Id,
                (ra, r) => r
            )
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task<List<TUser>> GetAssignedUsersAsync<TUser>(Guid roleId, CancellationToken cancellationToken)
        where TUser : User
    {
        return await _dbContext.Set<RoleAssignment>()
            .Where(x => x.RoleId == roleId)
            .Join(
                _dbContext.Set<TUser>(),
                ra => ra.UserId,
                u => u.Id,
                (ra, u) => u
            )
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task<List<TPermission>> GetRolePermissionsAsync<TPermission>(Guid roleId, CancellationToken cancellationToken)
        where TPermission : Permission
    {
        var permissions = _dbContext.Set<TPermission>();

        return await _readOnlySet
            .Where(x => x.Id == roleId)
            .SelectMany(x => x.PermissionAssignments)
            .Join(
                permissions,
                pa => pa.PermissionId,
                p => p.Id,
                (pa, p) => p)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task<List<TPermission>> GetUserPermissionsAsync<TPermission>(Guid userId, CancellationToken cancellationToken)
        where TPermission : Permission
    {
        var permissions = _dbContext.Set<TPermission>();

        return await _dbContext.Set<RoleAssignment>()
            .Where(x => x.UserId == userId)
            .Join(
                _readOnlySet,
                ra => ra.RoleId,
                r => r.Id,
                (ra, r) => r)
            .SelectMany(x => x.PermissionAssignments)
            .Join(
                permissions,
                pa => pa.PermissionId,
                p => p.Id,
                (pa, p) => p)
            .Distinct()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _readOnlySet
            .AnyAsync(x => x.Id == id, cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        _ = await _dbContext
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
