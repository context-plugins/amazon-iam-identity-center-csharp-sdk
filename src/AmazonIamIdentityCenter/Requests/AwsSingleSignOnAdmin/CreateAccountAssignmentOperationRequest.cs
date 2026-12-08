using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the CreateAccountAssignment operation.
/// </summary>
public sealed record CreateAccountAssignmentOperationRequest
{
    public required XAmzTargetCreateAccountAssignment XAmzTarget { get; init; }
}
