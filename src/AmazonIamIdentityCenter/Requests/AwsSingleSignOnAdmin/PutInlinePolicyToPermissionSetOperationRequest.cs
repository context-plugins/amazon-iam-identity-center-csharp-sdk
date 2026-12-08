using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the PutInlinePolicyToPermissionSet operation.
/// </summary>
public sealed record PutInlinePolicyToPermissionSetOperationRequest
{
    public required XAmzTargetPutInlinePolicyToPermissionSet XAmzTarget { get; init; }
}
