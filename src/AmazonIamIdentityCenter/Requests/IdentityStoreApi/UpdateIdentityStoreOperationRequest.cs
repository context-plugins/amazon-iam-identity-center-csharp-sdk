using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.IdentityStoreApi;

/// <summary>
/// The inputs of the UpdateIdentityStore operation.
/// </summary>
public sealed record UpdateIdentityStoreOperationRequest
{
    public required XAmzTargetUpdateIdentityStore XAmzTarget { get; init; }
}
