using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSsoIdentityStore;

/// <summary>
/// The inputs of the DeleteGroup operation.
/// </summary>
public sealed record DeleteGroupOperationRequest
{
    public required XAmzTargetDeleteGroup XAmzTarget { get; init; }
}
