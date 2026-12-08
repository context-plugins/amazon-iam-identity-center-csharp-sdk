using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the DescribeInstanceAccessControlAttributeConfiguration operation.
/// </summary>
public sealed record DescribeInstanceAccessControlAttributeConfigurationOperationRequest
{
    public required XAmzTargetDescribeInstanceAccessControlAttributeConfiguration XAmzTarget { get; init; }
}
