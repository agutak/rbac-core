namespace AHutak.Rbac.Core.Abstractions.Entities;

public class OperationsOnObjectPermission : Permission
{
    private readonly List<IRbacOperation> _operations = [];

    public OperationsOnObjectPermission(
        Guid id,
        string name,
        string? description,
        Guid objectId)
        : base(id, name, description)
    {
        ObjectId = objectId;
    }

    public OperationsOnObjectPermission(
        Guid id,
        string name,
        string? description,
        Guid objectId,
        List<IRbacOperation> rbacOperations)
        : this(id, name, description, objectId)
    {
        _operations = rbacOperations ?? throw new ArgumentNullException(nameof(rbacOperations));
    }

    public Guid ObjectId { get; init; }

    public IReadOnlyList<IRbacOperation> Operations => _operations.AsReadOnly();

    public static OperationsOnObjectPermission Create(
        Guid id,
        string name,
        string? description,
        Guid objectId,
        List<IRbacOperation> rbacOperations)
    {
        ValidateName(name);
        return new OperationsOnObjectPermission(id, name, description, objectId, rbacOperations);
    }
}
