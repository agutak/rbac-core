using AHutak.Rbac.Core.Abstractions.Entities;
using AHutak.Rbac.Core.Abstractions.Services;
using Microsoft.EntityFrameworkCore;

namespace AHutak.Rbac.Core.Persistence.EntityFramework;

public class PermissionsRepository : PermissionsRepository<SimplePermission>
{
    public PermissionsRepository(RbacDbContext dbContext) : base(dbContext)
    {
    }
}

public class PermissionsRepository<TPermission> : IPermissionsRepository<TPermission> where TPermission : Permission
{
    private readonly RbacDbContext _dbContext;
    private readonly DbSet<TPermission> _set;
    private readonly IQueryable<TPermission> _readOnlySet;

    public PermissionsRepository(RbacDbContext dbContext)
    {
        _dbContext = dbContext;
        _set = dbContext.Set<TPermission>();
        _readOnlySet = dbContext.Set<TPermission>().AsNoTracking();
    }

    public virtual async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _readOnlySet
            .AnyAsync(x => x.Id == id, cancellationToken);
    }
}
