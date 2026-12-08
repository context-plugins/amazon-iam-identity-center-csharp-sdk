using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the CreatePermissionSet operation.
/// </summary>
public sealed record CreatePermissionSetOperationRequest
{
    public required XAmzTargetCreatePermissionSet XAmzTarget { get; init; }
}
