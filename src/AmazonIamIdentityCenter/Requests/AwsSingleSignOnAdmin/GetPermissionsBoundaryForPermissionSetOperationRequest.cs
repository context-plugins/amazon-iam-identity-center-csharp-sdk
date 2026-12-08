using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the GetPermissionsBoundaryForPermissionSet operation.
/// </summary>
public sealed record GetPermissionsBoundaryForPermissionSetOperationRequest
{
    public required XAmzTargetGetPermissionsBoundaryForPermissionSet XAmzTarget { get; init; }
}
