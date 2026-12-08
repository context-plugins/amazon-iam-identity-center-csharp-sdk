using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the DescribeApplicationProvider operation.
/// </summary>
public sealed record DescribeApplicationProviderOperationRequest
{
    public required XAmzTargetDescribeApplicationProvider XAmzTarget { get; init; }
}
