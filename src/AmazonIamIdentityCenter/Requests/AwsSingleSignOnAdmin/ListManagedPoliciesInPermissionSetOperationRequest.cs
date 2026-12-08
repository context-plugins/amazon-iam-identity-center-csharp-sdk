using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the ListManagedPoliciesInPermissionSet operation.
/// </summary>
public sealed record ListManagedPoliciesInPermissionSetOperationRequest
{
    public required XAmzTargetListManagedPoliciesInPermissionSet XAmzTarget { get; init; }
}
