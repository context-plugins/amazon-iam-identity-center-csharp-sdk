using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSsoIdentityStore;

/// <summary>
/// The inputs of the ListGroupMemberships operation.
/// </summary>
public sealed record ListGroupMembershipsOperationRequest
{
    public required XAmzTargetListGroupMemberships XAmzTarget { get; init; }
}
