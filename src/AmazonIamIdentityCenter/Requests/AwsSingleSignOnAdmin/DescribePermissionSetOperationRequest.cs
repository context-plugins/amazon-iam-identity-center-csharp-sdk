using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the DescribePermissionSet operation.
/// </summary>
public sealed record DescribePermissionSetOperationRequest
{
    public required XAmzTargetDescribePermissionSet XAmzTarget { get; init; }
}
