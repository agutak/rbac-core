using AHutak.Rbac.Core.Abstractions.Entities;
using AHutak.Rbac.Core.Abstractions.Entities.UserAggregate;
using Microsoft.EntityFrameworkCore;

namespace AHutak.Rbac.Core.Persistence.EntityFramework;

public class RbacDbContext : RbacDbContext<Role, SimplePermission, User, RbacSession>
{
    public RbacDbContext(DbContextOptions<RbacDbContext> options) : base(options) { }

    protected RbacDbContext(DbContextOptions options) : base(options) { }
}

public abstract class RbacDbContext<TRole, TPermission, TUser, TSession> : DbContext
    where TRole : Role
    where TPermission : Permission
    where TUser : User
    where TSession : RbacSession
{
    public const string DefaultSchema = "rbac";

    public RbacDbContext(DbContextOptions<RbacDbContext<TRole, TPermission, TUser, TSession>> options) : base(options) { }

    protected RbacDbContext(DbContextOptions options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(DefaultSchema);

        modelBuilder.ApplyConfiguration(new RoleAssignmentEntityConfiguration());
        modelBuilder.ApplyConfiguration(new PermissionAssignmentEntityConfiguration());
        modelBuilder.ApplyConfiguration(new RoleEntityConfiguration<TRole>());
        modelBuilder.ApplyConfiguration(new PermissionEntityConfiguration<TPermission>());
        modelBuilder.ApplyConfiguration(new UserEntityConfiguration<TUser>());
        modelBuilder.ApplyConfiguration(new RbacSessionEntityConfiguration<TSession>());
        modelBuilder.ApplyConfiguration(new RbacSessionRoleEntityConfiguration());
    }
}
