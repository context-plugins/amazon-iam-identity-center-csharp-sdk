using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Instance;

/// <summary>
/// The inputs of the ListInstances2 operation.
/// </summary>
public sealed record ListInstances2Request
{
    public required XAmzTargetListInstances XAmzTarget { get; init; }
}
