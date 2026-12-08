using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Region;

/// <summary>
/// The inputs of the DescribeRegion operation.
/// </summary>
public sealed record DescribeRegionOperationRequest
{
    public required XAmzTargetDescribeRegion XAmzTarget { get; init; }
}
