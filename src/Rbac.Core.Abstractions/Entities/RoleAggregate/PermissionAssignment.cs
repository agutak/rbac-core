namespace AHutak.Rbac.Core.Abstractions.Entities;

public class PermissionAssignment
{
    public PermissionAssignment(Guid roleId, Guid permissionId)
    {
        RoleId = roleId;
        PermissionId = permissionId;
    }

    public Guid PermissionId { get; init; }
    public Guid RoleId { get; init; }
}
