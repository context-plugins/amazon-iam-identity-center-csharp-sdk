using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the ListCustomerManagedPolicyReferencesInPermissionSet operation.
/// </summary>
public sealed record ListCustomerManagedPolicyReferencesInPermissionSetOperationRequest
{
    public required XAmzTargetListCustomerManagedPolicyReferencesInPermissionSet XAmzTarget { get; init; }
}
