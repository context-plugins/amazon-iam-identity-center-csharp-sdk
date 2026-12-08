using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the ListPermissionSets operation.
/// </summary>
public sealed record ListPermissionSetsOperationRequest
{
    public required XAmzTargetListPermissionSets XAmzTarget { get; init; }
}
