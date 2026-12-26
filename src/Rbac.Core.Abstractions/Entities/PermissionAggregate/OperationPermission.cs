namespace AHutak.Rbac.Core.Abstractions.Entities;

public class OperationPermission : Permission
{
    protected OperationPermission(
        Guid id,
        string name,
        string? description,
        Guid operationId)
        : base(id, name, description)
    {
        OperationId = operationId;
    }

    protected OperationPermission(
        Guid id,
        string name,
        string? description,
        IRbacOperation rbacOperation)
        : base(id, name, description)
    {
        OperationId = rbacOperation.Id;
    }

    public Guid OperationId { get; init; }

    public static OperationPermission Create(
        Guid id,
        string name,
        string? description,
        Guid operationId)
    {
        ValidateName(name);
        return new OperationPermission(id, name, description, operationId);
    }

    public static OperationPermission Create(
        Guid id,
        string name,
        string? description,
        IRbacOperation rbacOperation)
    {
        ValidateName(name);

        ArgumentNullException.ThrowIfNull(rbacOperation, nameof(rbacOperation));

        return new OperationPermission(id, name, description, rbacOperation);
    }
}
