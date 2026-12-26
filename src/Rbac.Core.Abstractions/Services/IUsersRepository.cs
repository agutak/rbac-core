using AHutak.Rbac.Core.Abstractions.Entities.UserAggregate;

namespace AHutak.Rbac.Core.Abstractions.Services;

public interface IUsersRepository<TUser> where TUser : User
{
    Task<TUser?> GetAggregateAsync(Guid id, CancellationToken cancellationToken);

    Task AddAsync(TUser user, CancellationToken cancellationToken);

    Task UpdateAsync(TUser user, CancellationToken cancellationToken);

    Task DeleteAsync(TUser user, CancellationToken cancellationToken);

    Task<bool> UserHasRoleAsync(Guid userId, Guid roleId, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
