using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Region;

/// <summary>
/// The inputs of the ListRegions operation.
/// </summary>
public sealed record ListRegionsOperationRequest
{
    public required XAmzTargetListRegions XAmzTarget { get; init; }
}
