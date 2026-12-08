using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the ListAccountAssignments operation.
/// </summary>
public sealed record ListAccountAssignmentsOperationRequest
{
    public required XAmzTargetListAccountAssignments XAmzTarget { get; init; }
}
