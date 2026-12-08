using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSsoIdentityStore;

/// <summary>
/// The inputs of the GetGroupMembershipId operation.
/// </summary>
public sealed record GetGroupMembershipIdOperationRequest
{
    public required XAmzTargetGetGroupMembershipId XAmzTarget { get; init; }
}
