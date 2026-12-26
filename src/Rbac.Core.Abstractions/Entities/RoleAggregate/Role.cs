namespace AHutak.Rbac.Core.Abstractions.Entities;

public class Role : Entity
{
    private readonly List<PermissionAssignment> _permissionAssignments = [];

    protected Role(Guid id, string name, string? description) : base(id)
    {
        Name = name;
        Description = description;
    }

    public string Name { get; protected set; }
    public string? Description { get; protected set; }

    public IReadOnlyList<PermissionAssignment> PermissionAssignments =>
        _permissionAssignments.AsReadOnly();

    public static Role Create(Guid id, string name, string? description)
    {
        ValidateName(name);
        return new Role(id, name, description);
    }

    public virtual void UpdateInfo(string name, string? description)
    {
        ValidateName(name);

        Name = name;
        Description = description;
    }

    public virtual void GrantPermission(Guid permissionId)
    {
        if (_permissionAssignments.Any(x => x.PermissionId == permissionId))
            return;

        _permissionAssignments.Add(new PermissionAssignment(permissionId, Id));
    }

    public virtual void RevokePermission(Guid permissionId)
    {
        _ = _permissionAssignments.RemoveAll(x => x.PermissionId == permissionId);
    }

    public virtual void RevokeAllPermissions()
    {
        _permissionAssignments.Clear();
    }

    public virtual void UpdatePermissionAssignments(IEnumerable<Guid> permissionIds)
    {
        var currentPermissionIds = _permissionAssignments.Select(x => x.PermissionId).ToList();
        var permissionIdsToAdd = permissionIds.Except(currentPermissionIds).ToList();
        var permissionIdsToRemove = currentPermissionIds.Except(permissionIds).ToList();

        _ = _permissionAssignments.RemoveAll(x => permissionIdsToRemove.Contains(x.PermissionId));

        foreach (var permissionId in permissionIdsToAdd)
        {
            _permissionAssignments.Add(new PermissionAssignment(Id, permissionId));
        }
    }

    private static void ValidateName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
    }
}
