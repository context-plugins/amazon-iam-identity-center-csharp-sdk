using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSsoIdentityStore;

/// <summary>
/// The inputs of the DeleteUser operation.
/// </summary>
public sealed record DeleteUserOperationRequest
{
    public required XAmzTargetDeleteUser XAmzTarget { get; init; }
}
