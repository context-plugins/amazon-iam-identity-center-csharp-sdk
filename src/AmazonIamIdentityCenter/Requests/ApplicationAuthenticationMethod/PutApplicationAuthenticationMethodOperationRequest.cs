using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationAuthenticationMethod;

/// <summary>
/// The inputs of the PutApplicationAuthenticationMethod operation.
/// </summary>
public sealed record PutApplicationAuthenticationMethodOperationRequest
{
    public required XAmzTargetAwsSingleSignOnApplicationAuthenticationMethodApi XAmzTarget { get; init; }
}
