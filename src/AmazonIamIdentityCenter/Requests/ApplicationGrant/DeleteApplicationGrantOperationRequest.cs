using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationGrant;

/// <summary>
/// The inputs of the DeleteApplicationGrant operation.
/// </summary>
public sealed record DeleteApplicationGrantOperationRequest
{
    public required XAmzTargetDeleteApplicationGrant XAmzTarget { get; init; }
}
