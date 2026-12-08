using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSsoIdentityStore;

/// <summary>
/// The inputs of the DescribeGroup operation.
/// </summary>
public sealed record DescribeGroupOperationRequest
{
    public required XAmzTargetDescribeGroup XAmzTarget { get; init; }
}
