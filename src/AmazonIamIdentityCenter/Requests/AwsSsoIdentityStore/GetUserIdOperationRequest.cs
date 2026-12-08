using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSsoIdentityStore;

/// <summary>
/// The inputs of the GetUserId operation.
/// </summary>
public sealed record GetUserIdOperationRequest
{
    public required XAmzTargetGetUserId XAmzTarget { get; init; }
}
