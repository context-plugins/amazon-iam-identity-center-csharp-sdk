using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.TrustedTokenIssuer;

/// <summary>
/// The inputs of the DeleteTrustedTokenIssuer operation.
/// </summary>
public sealed record DeleteTrustedTokenIssuerOperationRequest
{
    public required XAmzTargetDeleteTrustedTokenIssuer XAmzTarget { get; init; }
}
