using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSsoIdentityStore;

/// <summary>
/// The inputs of the DescribeUser operation.
/// </summary>
public sealed record DescribeUserOperationRequest
{
    public required XAmzTargetDescribeUser XAmzTarget { get; init; }
}
