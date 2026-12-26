namespace AHutak.Rbac.Core.Abstractions.Entities;

public class BaseRbacOperationOnObject : IRbacOperationOnObject
{
    protected BaseRbacOperationOnObject() { }

    public BaseRbacOperationOnObject(Guid operationId, Guid objectId)
    {
        OperationId = operationId;
        ObjectId = objectId;
    }

    public BaseRbacOperationOnObject(IRbacOperation rbacOperation, IRbacObject rbacObject)
    {
        ArgumentNullException.ThrowIfNull(rbacOperation, nameof(rbacOperation));
        ArgumentNullException.ThrowIfNull(rbacObject, nameof(rbacObject));

        OperationId = rbacOperation.Id;
        ObjectId = rbacObject.Id;
    }

    public Guid OperationId { get; init; }
    public Guid ObjectId { get; init; }
}
