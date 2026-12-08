using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Region;

/// <summary>
/// The inputs of the RemoveRegion operation.
/// </summary>
public sealed record RemoveRegionOperationRequest
{
    public required XAmzTargetRemoveRegion XAmzTarget { get; init; }
}
