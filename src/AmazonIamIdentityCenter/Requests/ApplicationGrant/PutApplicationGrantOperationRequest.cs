using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationGrant;

/// <summary>
/// The inputs of the PutApplicationGrant operation.
/// </summary>
public sealed record PutApplicationGrantOperationRequest
{
    public required XAmzTargetAwsSingleSignOnApplicationGrantApi XAmzTarget { get; init; }
}
