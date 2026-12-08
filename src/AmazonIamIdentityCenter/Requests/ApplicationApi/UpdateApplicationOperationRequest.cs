using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationApi;

/// <summary>
/// The inputs of the UpdateApplication operation.
/// </summary>
public sealed record UpdateApplicationOperationRequest
{
    public required XAmzTargetUpdateApplication XAmzTarget { get; init; }
}
