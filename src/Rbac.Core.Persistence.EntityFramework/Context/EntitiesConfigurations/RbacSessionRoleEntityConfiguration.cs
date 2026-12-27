using AHutak.Rbac.Core.Abstractions.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AHutak.Rbac.Core.Persistence.EntityFramework;

internal sealed class RbacSessionRoleEntityConfiguration : IEntityTypeConfiguration<RbacSessionRole>
{
    private static readonly string _keyPropertyName = "_id";

    public void Configure(EntityTypeBuilder<RbacSessionRole> builder)
    {
        builder.ToTable("RbacSessionRoles");

        builder.Property<int>(_keyPropertyName);

        builder.HasKey(_keyPropertyName);
    }
}
