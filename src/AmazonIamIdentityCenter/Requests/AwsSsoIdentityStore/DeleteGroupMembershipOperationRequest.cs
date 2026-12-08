using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSsoIdentityStore;

/// <summary>
/// The inputs of the DeleteGroupMembership operation.
/// </summary>
public sealed record DeleteGroupMembershipOperationRequest
{
    public required XAmzTargetDeleteGroupMembership XAmzTarget { get; init; }
}
