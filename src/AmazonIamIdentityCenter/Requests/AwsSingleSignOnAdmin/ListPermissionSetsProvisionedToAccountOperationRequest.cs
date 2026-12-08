using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the ListPermissionSetsProvisionedToAccount operation.
/// </summary>
public sealed record ListPermissionSetsProvisionedToAccountOperationRequest
{
    public required XAmzTargetListPermissionSetsProvisionedToAccount XAmzTarget { get; init; }
}
