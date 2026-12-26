namespace AHutak.Rbac.Core.Abstractions.Entities;

public abstract class Permission : Entity
{
    protected Permission(Guid id, string name, string? description) : base(id)
    {
        Name = name;
        Description = description;
    }

    public string Name { get; protected set; }
    public string? Description { get; protected set; }

    public virtual void UpdateInfo(string name, string? description)
    {
        ValidateName(name);

        Name = name;
        Description = description;
    }

    protected static void ValidateName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
    }
}
