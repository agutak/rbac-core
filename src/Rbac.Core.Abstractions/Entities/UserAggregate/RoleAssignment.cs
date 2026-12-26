namespace AHutak.Rbac.Core.Abstractions.Entities.UserAggregate;

public class RoleAssignment
{
    public RoleAssignment(Guid userId, Guid roleId)
    {
        UserId = userId;
        RoleId = roleId;
    }

    public Guid UserId { get; init; }
    public Guid RoleId { get; init; }
}
