using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationAuthenticationMethod;

/// <summary>
/// The inputs of the GetApplicationAuthenticationMethod operation.
/// </summary>
public sealed record GetApplicationAuthenticationMethodOperationRequest
{
    public required XAmzTargetGetApplicationAuthenticationMethod XAmzTarget { get; init; }
}
