using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSsoIdentityStore;

/// <summary>
/// The inputs of the IsMemberInGroups operation.
/// </summary>
public sealed record IsMemberInGroupsOperationRequest
{
    public required XAmzTargetAwsSingleSignOnAwsSsoIdentityStoreApi XAmzTarget { get; init; }
}
