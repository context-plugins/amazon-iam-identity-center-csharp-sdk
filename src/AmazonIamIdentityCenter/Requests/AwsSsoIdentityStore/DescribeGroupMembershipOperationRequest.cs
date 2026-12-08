using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSsoIdentityStore;

/// <summary>
/// The inputs of the DescribeGroupMembership operation.
/// </summary>
public sealed record DescribeGroupMembershipOperationRequest
{
    public required XAmzTargetDescribeGroupMembership XAmzTarget { get; init; }
}
