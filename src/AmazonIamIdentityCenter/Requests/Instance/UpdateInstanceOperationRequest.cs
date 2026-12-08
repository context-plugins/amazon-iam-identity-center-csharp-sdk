using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Instance;

/// <summary>
/// The inputs of the UpdateInstance operation.
/// </summary>
public sealed record UpdateInstanceOperationRequest
{
    public required XAmzTargetUpdateInstance XAmzTarget { get; init; }
}
