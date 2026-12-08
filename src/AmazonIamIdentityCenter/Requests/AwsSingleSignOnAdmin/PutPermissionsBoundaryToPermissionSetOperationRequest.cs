using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the PutPermissionsBoundaryToPermissionSet operation.
/// </summary>
public sealed record PutPermissionsBoundaryToPermissionSetOperationRequest
{
    public required XAmzTargetPutPermissionsBoundaryToPermissionSet XAmzTarget { get; init; }
}
