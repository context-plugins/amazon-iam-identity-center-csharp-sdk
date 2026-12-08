using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationGrant;

/// <summary>
/// The inputs of the ListApplicationGrants operation.
/// </summary>
public sealed record ListApplicationGrantsOperationRequest
{
    public required XAmzTargetListApplicationGrants XAmzTarget { get; init; }
}
