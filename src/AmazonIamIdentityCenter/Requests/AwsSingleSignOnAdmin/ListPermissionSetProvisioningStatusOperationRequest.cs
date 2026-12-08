using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the ListPermissionSetProvisioningStatus operation.
/// </summary>
public sealed record ListPermissionSetProvisioningStatusOperationRequest
{
    public required XAmzTargetListPermissionSetProvisioningStatus XAmzTarget { get; init; }
}
