using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the ProvisionPermissionSet operation.
/// </summary>
public sealed record ProvisionPermissionSetOperationRequest
{
    public required XAmzTargetProvisionPermissionSet XAmzTarget { get; init; }
}
