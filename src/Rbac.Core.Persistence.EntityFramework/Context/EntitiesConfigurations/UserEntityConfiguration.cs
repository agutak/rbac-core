using AHutak.Rbac.Core.Abstractions.Entities.UserAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AHutak.Rbac.Core.Persistence.EntityFramework;

internal sealed class UserEntityConfiguration<TUser> : IEntityTypeConfiguration<TUser>
    where TUser : User
{
    private static readonly string _keyPropertyName = "_id";

    public void Configure(EntityTypeBuilder<TUser> builder)
    {
        builder.ToTable("Users");

        builder.Property<int>(_keyPropertyName);
        builder.HasKey(_keyPropertyName);

        builder.Metadata
            .FindNavigation(nameof(User.RoleAssignments))?
            .SetPropertyAccessMode(PropertyAccessMode.Field);

        builder
            .HasMany(x => x.RoleAssignments)
            .WithOne()
            .HasPrincipalKey(x => x.Id)
            .IsRequired();

        builder
            .HasIndex(x => x.Id)
            .IsUnique();
    }
}
