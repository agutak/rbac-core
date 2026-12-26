namespace AHutak.Rbac.Core.Abstractions.Entities;

public class SimplePermission : Permission
{
    public SimplePermission(
        Guid id,
        string name,
        string? description)
        : base(id, name, description)
    {

    }

    public static SimplePermission Create(
        Guid id,
        string name,
        string? description)
    {
        ValidateName(name);

        return new SimplePermission(id, name, description);
    }
}
