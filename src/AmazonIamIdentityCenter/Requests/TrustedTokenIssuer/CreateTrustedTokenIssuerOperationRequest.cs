using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.TrustedTokenIssuer;

/// <summary>
/// The inputs of the CreateTrustedTokenIssuer operation.
/// </summary>
public sealed record CreateTrustedTokenIssuerOperationRequest
{
    public required XAmzTargetAwsSingleSignOnTrustedTokenIssuerApi XAmzTarget { get; init; }
}
