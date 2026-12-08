using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationAssignmentApi;

/// <summary>
/// The inputs of the CreateApplicationAssignment operation.
/// </summary>
public sealed record CreateApplicationAssignmentOperationRequest
{
    public required XAmzTargetAwsSingleSignOnApplicationAssignmentApi XAmzTarget { get; init; }
}
