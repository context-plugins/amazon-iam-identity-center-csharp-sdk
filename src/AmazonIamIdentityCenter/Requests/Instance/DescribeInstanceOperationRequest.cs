using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Instance;

/// <summary>
/// The inputs of the DescribeInstance operation.
/// </summary>
public sealed record DescribeInstanceOperationRequest
{
    public required XAmzTargetDescribeInstance XAmzTarget { get; init; }
}
