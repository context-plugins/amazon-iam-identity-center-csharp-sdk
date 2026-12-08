using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the UpdatePermissionSet operation.
/// </summary>
public sealed record UpdatePermissionSetOperationRequest
{
    public required XAmzTargetUpdatePermissionSet XAmzTarget { get; init; }
}
