using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the AttachManagedPolicyToPermissionSet operation.
/// </summary>
public sealed record AttachManagedPolicyToPermissionSetOperationRequest
{
    public required XAmzTargetAttachManagedPolicyToPermissionSet XAmzTarget { get; init; }
}
