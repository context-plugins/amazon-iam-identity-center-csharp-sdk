using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSsoIdentityStore;

/// <summary>
/// The inputs of the ListGroupMembershipsForMember operation.
/// </summary>
public sealed record ListGroupMembershipsForMemberOperationRequest
{
    public required XAmzTargetListGroupMembershipsForMember XAmzTarget { get; init; }
}
