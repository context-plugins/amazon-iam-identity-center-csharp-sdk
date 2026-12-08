using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.TrustedTokenIssuer;

/// <summary>
/// The inputs of the UpdateTrustedTokenIssuer operation.
/// </summary>
public sealed record UpdateTrustedTokenIssuerOperationRequest
{
    public required XAmzTargetUpdateTrustedTokenIssuer XAmzTarget { get; init; }
}
