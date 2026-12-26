namespace AHutak.Rbac.Core.Abstractions.Entities.UserAggregate;

public class User : Entity
{
    private readonly List<RoleAssignment> _roleAssignments = [];

    protected User(Guid id) : base(id)
    {

    }

    public IReadOnlyList<RoleAssignment> RoleAssignments =>
        _roleAssignments.AsReadOnly();

    public static User Create(Guid id)
    {
        return new User(id);
    }

    public virtual void AssignRole(Guid roleId)
    {
        if (_roleAssignments.Any(x => x.RoleId == roleId))
            return;

        _roleAssignments.Add(new RoleAssignment(Id, roleId));
    }

    public virtual void DeassignRole(Guid roleId)
    {
        _ = _roleAssignments.RemoveAll(x => x.RoleId == roleId);
    }

    public virtual void DeassignAllRoles()
    {
        _roleAssignments.Clear();
    }

    public virtual void UpdateRoleAssignments(IEnumerable<Guid> roleIds)
    {
        var currentRoleIds = _roleAssignments.Select(x => x.RoleId).ToList();
        var rolesToRemove = currentRoleIds.Except(roleIds).ToList();
        var rolesToAdd = roleIds.Except(currentRoleIds).ToList();

        _ = _roleAssignments.RemoveAll(x => rolesToRemove.Contains(x.RoleId));

        foreach (var roleId in rolesToAdd)
        {
            _roleAssignments.Add(new RoleAssignment(Id, roleId));
        }
    }
}
