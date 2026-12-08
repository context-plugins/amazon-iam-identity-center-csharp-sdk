using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the DeletePermissionsBoundaryFromPermissionSet operation.
/// </summary>
public sealed record DeletePermissionsBoundaryFromPermissionSetOperationRequest
{
    public required XAmzTargetDeletePermissionsBoundaryFromPermissionSet XAmzTarget { get; init; }
}
