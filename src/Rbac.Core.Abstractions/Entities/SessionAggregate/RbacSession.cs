namespace AHutak.Rbac.Core.Abstractions.Entities;

public class RbacSession : Entity
{
    private readonly List<RbacSessionRole> _rbacSessionRoles = [];

    protected RbacSession(Guid id, string name, string? description, Guid userId)
        : base(id)
    {
        Name = name;
        Description = description;
        UserId = userId;
    }

    public string Name { get; init; }
    public string? Description { get; init; }
    public Guid UserId { get; init; }

    public IReadOnlyList<RbacSessionRole> RbacSessionRoles =>
        _rbacSessionRoles.AsReadOnly();

    private void AddRoles(List<Guid> rolesIds)
    {
        foreach (var roleId in rolesIds)
            AddActiveRole(roleId);
    }

    public void AddActiveRole(Guid roleId)
    {
        if (_rbacSessionRoles.Any(x => x.RoleId == roleId))
            return;

        _rbacSessionRoles.Add(new(Id, roleId));
    }

    public void DropActiveRole(Guid roleId)
    {
        var sessionRole = _rbacSessionRoles.FirstOrDefault(x => x.RoleId == roleId);

        if (sessionRole is null)
            return;

        _rbacSessionRoles.Remove(sessionRole);
    }

    public static RbacSession Create(Guid id, string name, string? description, Guid userId, List<Guid> rolesIds)
    {
        var session = new RbacSession(id, name, description, userId);
        session.AddRoles(rolesIds);
        return session;
    }
}
