using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Region;

/// <summary>
/// The inputs of the AddRegion operation.
/// </summary>
public sealed record AddRegionOperationRequest
{
    public required XAmzTargetAwsSingleSignOnRegionApi XAmzTarget { get; init; }
}
