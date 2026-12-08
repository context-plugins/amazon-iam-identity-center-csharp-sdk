using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the DeleteAccountAssignment operation.
/// </summary>
public sealed record DeleteAccountAssignmentOperationRequest
{
    public required XAmzTargetDeleteAccountAssignment XAmzTarget { get; init; }
}
