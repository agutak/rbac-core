namespace AHutak.Rbac.Core.Abstractions.Entities;

public class OperationOnObjectPermission : Permission
{
    protected OperationOnObjectPermission(
        Guid id,
        string name,
        string? description,
        Guid operationId,
        Guid objectId)
        : base(id, name, description)
    {
        OperationId = operationId;
        ObjectId = objectId;
    }

    protected OperationOnObjectPermission(
        Guid id,
        string name,
        string? description,
        IRbacOperation rbacOperation,
        IRbacObject rbacObject)
        : base(id, name, description)
    {
        ArgumentNullException.ThrowIfNull(rbacOperation, nameof(rbacOperation));
        ArgumentNullException.ThrowIfNull(rbacObject, nameof(rbacObject));

        OperationId = rbacOperation.Id;
        ObjectId = rbacObject.Id;
    }

    public Guid OperationId { get; init; }
    public Guid ObjectId { get; init; }

    public static OperationOnObjectPermission Create(
        Guid id,
        string name,
        string? description,
        Guid operationId,
        Guid objectId)
    {
        ValidateName(name);
        return new OperationOnObjectPermission(id, name, description, operationId, objectId);
    }

    public static OperationOnObjectPermission Create(
        Guid id,
        string name,
        string? description,
        IRbacOperation rbacOperation,
        IRbacObject rbacObject)
    {
        ValidateName(name);
        ArgumentNullException.ThrowIfNull(rbacOperation, nameof(rbacOperation));
        ArgumentNullException.ThrowIfNull(rbacObject, nameof(rbacObject));

        return new OperationOnObjectPermission(id, name, description, rbacOperation, rbacObject);
    }
}
