using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationAuthenticationMethod;

/// <summary>
/// The inputs of the DeleteApplicationAuthenticationMethod operation.
/// </summary>
public sealed record DeleteApplicationAuthenticationMethodOperationRequest
{
    public required XAmzTargetDeleteApplicationAuthenticationMethod XAmzTarget { get; init; }
}
