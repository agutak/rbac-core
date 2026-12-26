namespace AHutak.Rbac.Core.Abstractions.Entities;

public interface IRbacOperationOnObject
{
    Guid OperationId { get; init; }
    Guid ObjectId { get; init; }
}
