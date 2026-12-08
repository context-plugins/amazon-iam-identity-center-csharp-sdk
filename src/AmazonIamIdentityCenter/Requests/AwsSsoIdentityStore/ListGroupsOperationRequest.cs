using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSsoIdentityStore;

/// <summary>
/// The inputs of the ListGroups operation.
/// </summary>
public sealed record ListGroupsOperationRequest
{
    public required XAmzTargetListGroups XAmzTarget { get; init; }
}
