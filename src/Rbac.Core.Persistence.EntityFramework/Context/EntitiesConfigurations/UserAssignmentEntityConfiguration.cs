using AHutak.Rbac.Core.Abstractions.Entities.UserAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AHutak.Rbac.Core.Persistence.EntityFramework;

internal sealed class UserAssignmentEntityConfiguration : IEntityTypeConfiguration<RoleAssignment>
{
    private static readonly string _keyPropertyName = "_id";

    public void Configure(EntityTypeBuilder<RoleAssignment> builder)
    {
        builder.ToTable("UserAssignments");

        builder.Property<int>(_keyPropertyName);

        builder.HasKey(_keyPropertyName);
    }
}
