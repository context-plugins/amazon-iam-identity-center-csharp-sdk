using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the DeletePermissionSet operation.
/// </summary>
public sealed record DeletePermissionSetOperationRequest
{
    public required XAmzTargetDeletePermissionSet XAmzTarget { get; init; }
}
