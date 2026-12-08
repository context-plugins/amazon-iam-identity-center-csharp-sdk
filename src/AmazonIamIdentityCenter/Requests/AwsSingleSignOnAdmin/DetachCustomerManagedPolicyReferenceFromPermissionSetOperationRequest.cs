using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the DetachCustomerManagedPolicyReferenceFromPermissionSet operation.
/// </summary>
public sealed record DetachCustomerManagedPolicyReferenceFromPermissionSetOperationRequest
{
    public required XAmzTargetDetachCustomerManagedPolicyReferenceFromPermissionSet XAmzTarget { get; init; }
}
