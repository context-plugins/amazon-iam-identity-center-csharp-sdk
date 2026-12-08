using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Instance;

/// <summary>
/// The inputs of the DeleteInstance operation.
/// </summary>
public sealed record DeleteInstanceOperationRequest
{
    public required XAmzTargetDeleteInstance XAmzTarget { get; init; }
}
