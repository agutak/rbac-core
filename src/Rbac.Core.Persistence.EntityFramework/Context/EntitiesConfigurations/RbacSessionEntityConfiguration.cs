using AHutak.Rbac.Core.Abstractions.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AHutak.Rbac.Core.Persistence.EntityFramework;

internal sealed class RbacSessionEntityConfiguration<TSession> : IEntityTypeConfiguration<TSession>
    where TSession : RbacSession
{
    private static readonly string _keyPropertyName = "_id";

    public void Configure(EntityTypeBuilder<TSession> builder)
    {
        builder.ToTable("RbacSessions");

        builder.Property<int>(_keyPropertyName);
        builder.HasKey(_keyPropertyName);

        builder.Metadata
            .FindNavigation(nameof(RbacSession.RbacSessionRoles))?
            .SetPropertyAccessMode(PropertyAccessMode.Field);

        builder
            .HasMany(x => x.RbacSessionRoles)
            .WithOne()
            .HasPrincipalKey(x => x.Id)
            .IsRequired();

        builder
            .HasIndex(x => x.Id)
            .IsUnique();
    }
}
