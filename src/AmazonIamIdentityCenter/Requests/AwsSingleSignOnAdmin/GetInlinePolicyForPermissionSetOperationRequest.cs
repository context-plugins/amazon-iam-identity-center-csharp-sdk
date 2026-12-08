using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the GetInlinePolicyForPermissionSet operation.
/// </summary>
public sealed record GetInlinePolicyForPermissionSetOperationRequest
{
    public required XAmzTargetGetInlinePolicyForPermissionSet XAmzTarget { get; init; }
}
