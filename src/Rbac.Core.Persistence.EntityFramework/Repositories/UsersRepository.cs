using AHutak.Rbac.Core.Abstractions.Entities.UserAggregate;
using AHutak.Rbac.Core.Abstractions.Services;
using Microsoft.EntityFrameworkCore;

namespace AHutak.Rbac.Core.Persistence.EntityFramework;

public class UsersRepository : UsersRepository<User>
{
    public UsersRepository(RbacDbContext dbContext) : base(dbContext)
    {
    }
}

public class UsersRepository<TUser> : IUsersRepository<TUser> where TUser : User
{
    private readonly RbacDbContext _dbContext;
    private readonly DbSet<TUser> _set;
    private readonly IQueryable<TUser> _readOnlySet;

    public UsersRepository(RbacDbContext dbContext)
    {
        _dbContext = dbContext;
        _set = dbContext.Set<TUser>();
        _readOnlySet = dbContext.Set<TUser>().AsNoTracking();
    }

    public virtual async Task AddAsync(TUser user, CancellationToken cancellationToken)
    {
        _set.Add(user);

        await _dbContext
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task DeleteAsync(TUser user, CancellationToken cancellationToken)
    {
        _set.Remove(user);

        await _dbContext
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task<TUser?> GetAggregateAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _set
            .Include(x => x.RoleAssignments)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual async Task UpdateAsync(TUser user, CancellationToken cancellationToken)
    {
        _set.Update(user);

        await _dbContext
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public Task<bool> UserHasRoleAsync(Guid userId, Guid roleId, CancellationToken cancellationToken)
    {
        return _dbContext.Set<RoleAssignment>()
            .AnyAsync(x => x.UserId == userId && x.RoleId == roleId, cancellationToken);
    }

    public virtual async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        _ = await _dbContext
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
