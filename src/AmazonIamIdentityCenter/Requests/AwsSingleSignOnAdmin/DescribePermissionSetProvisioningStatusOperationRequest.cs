using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the DescribePermissionSetProvisioningStatus operation.
/// </summary>
public sealed record DescribePermissionSetProvisioningStatusOperationRequest
{
    public required XAmzTargetDescribePermissionSetProvisioningStatus XAmzTarget { get; init; }
}
