using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the DetachManagedPolicyFromPermissionSet operation.
/// </summary>
public sealed record DetachManagedPolicyFromPermissionSetOperationRequest
{
    public required XAmzTargetDetachManagedPolicyFromPermissionSet XAmzTarget { get; init; }
}
