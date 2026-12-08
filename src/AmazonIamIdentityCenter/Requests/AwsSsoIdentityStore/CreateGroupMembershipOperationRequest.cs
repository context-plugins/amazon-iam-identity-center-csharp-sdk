using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSsoIdentityStore;

/// <summary>
/// The inputs of the CreateGroupMembership operation.
/// </summary>
public sealed record CreateGroupMembershipOperationRequest
{
    public required XAmzTargetCreateGroupMembership XAmzTarget { get; init; }
}
