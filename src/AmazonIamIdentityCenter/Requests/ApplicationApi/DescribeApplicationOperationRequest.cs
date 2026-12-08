using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationApi;

/// <summary>
/// The inputs of the DescribeApplication operation.
/// </summary>
public sealed record DescribeApplicationOperationRequest
{
    public required XAmzTargetDescribeApplication XAmzTarget { get; init; }
}
