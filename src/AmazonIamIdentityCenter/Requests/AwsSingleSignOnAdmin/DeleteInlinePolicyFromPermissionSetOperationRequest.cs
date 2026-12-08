using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the DeleteInlinePolicyFromPermissionSet operation.
/// </summary>
public sealed record DeleteInlinePolicyFromPermissionSetOperationRequest
{
    public required XAmzTargetDeleteInlinePolicyFromPermissionSet XAmzTarget { get; init; }
}
