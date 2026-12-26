namespace AHutak.Rbac.Core.Abstractions.Entities;

public class OperationOnObjectsPermission : Permission
{
    private readonly List<IRbacObject> _objects = [];

    protected OperationOnObjectsPermission(
        Guid id,
        string name,
        string? description,
        Guid operationId)
        : base(id, name, description)
    {
        OperationId = operationId;
    }

    protected OperationOnObjectsPermission(
        Guid id,
        string name,
        string? description,
        Guid operationId,
        List<IRbacObject> rbacObjects)
        : this(id, name, description, operationId)
    {
        _objects = rbacObjects ?? throw new ArgumentNullException(nameof(rbacObjects));
    }

    public Guid OperationId { get; init; }

    public IReadOnlyList<IRbacObject> Objects => _objects.AsReadOnly();

    public static OperationOnObjectsPermission Create(
        Guid id,
        string name,
        string? description,
        Guid operationId,
        List<IRbacObject> rbacObjects)
    {
        ValidateName(name);
        return new OperationOnObjectsPermission(id, name, description, operationId, rbacObjects);
    }
}
