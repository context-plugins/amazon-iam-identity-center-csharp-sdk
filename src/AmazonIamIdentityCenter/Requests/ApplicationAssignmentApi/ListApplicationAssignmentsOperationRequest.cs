using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationAssignmentApi;

/// <summary>
/// The inputs of the ListApplicationAssignments operation.
/// </summary>
public sealed record ListApplicationAssignmentsOperationRequest
{
    public required XAmzTargetListApplicationAssignments XAmzTarget { get; init; }
}
