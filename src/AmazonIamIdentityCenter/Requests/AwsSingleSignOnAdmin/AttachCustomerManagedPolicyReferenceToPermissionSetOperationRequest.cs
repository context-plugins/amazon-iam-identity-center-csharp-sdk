using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the AttachCustomerManagedPolicyReferenceToPermissionSet operation.
/// </summary>
public sealed record AttachCustomerManagedPolicyReferenceToPermissionSetOperationRequest
{
    public required XAmzTargetAwsSingleSignOnAwsSingleSignOnAdminApi XAmzTarget { get; init; }
}
