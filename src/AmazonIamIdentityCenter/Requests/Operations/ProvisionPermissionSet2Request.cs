using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the ProvisionPermissionSet2 operation.
/// </summary>
public sealed record ProvisionPermissionSet2Request
{
    public required XAmzTargetProvisionPermissionSet XAmzTarget { get; init; }
}
