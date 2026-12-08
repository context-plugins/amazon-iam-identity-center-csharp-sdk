using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationGrant;

/// <summary>
/// The inputs of the GetApplicationGrant operation.
/// </summary>
public sealed record GetApplicationGrantOperationRequest
{
    public required XAmzTargetGetApplicationGrant XAmzTarget { get; init; }
}
