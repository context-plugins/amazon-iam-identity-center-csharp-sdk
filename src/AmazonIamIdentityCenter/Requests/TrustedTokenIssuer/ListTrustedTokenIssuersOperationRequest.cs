using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.TrustedTokenIssuer;

/// <summary>
/// The inputs of the ListTrustedTokenIssuers operation.
/// </summary>
public sealed record ListTrustedTokenIssuersOperationRequest
{
    public required XAmzTargetListTrustedTokenIssuers XAmzTarget { get; init; }
}
