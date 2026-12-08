using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the ListAccountsForProvisionedPermissionSet operation.
/// </summary>
public sealed record ListAccountsForProvisionedPermissionSetOperationRequest
{
    public required XAmzTargetListAccountsForProvisionedPermissionSet XAmzTarget { get; init; }
}
