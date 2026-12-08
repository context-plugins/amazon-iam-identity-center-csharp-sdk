using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.TrustedTokenIssuer;

/// <summary>
/// The inputs of the DescribeTrustedTokenIssuer operation.
/// </summary>
public sealed record DescribeTrustedTokenIssuerOperationRequest
{
    public required XAmzTargetDescribeTrustedTokenIssuer XAmzTarget { get; init; }
}
