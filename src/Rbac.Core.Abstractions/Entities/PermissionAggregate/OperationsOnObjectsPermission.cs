namespace AHutak.Rbac.Core.Abstractions.Entities;

public class OperationsOnObjectsPermission : Permission
{
    private readonly List<IRbacOperationOnObject> _operationsOnObjects = [];

    protected OperationsOnObjectsPermission(
        Guid id,
        string name,
        string? description)
        : base(id, name, description) { }

    protected OperationsOnObjectsPermission(
        Guid id,
        string name,
        string? description,
        List<IRbacOperationOnObject> operationsOnObjects)
        : this(id, name, description)
    {
        _operationsOnObjects = operationsOnObjects;
    }

    public IReadOnlyList<IRbacOperationOnObject> OperationsOnObjects =>
        _operationsOnObjects.AsReadOnly();

    public static OperationsOnObjectsPermission Create(
        Guid id,
        string name,
        string? description,
        List<IRbacOperationOnObject> operationsOnObjects)
    {
        ValidateName(name);
        return new OperationsOnObjectsPermission(id, name, description, operationsOnObjects);
    }
}
