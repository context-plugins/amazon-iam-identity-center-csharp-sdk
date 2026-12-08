using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationAssignmentApi;

/// <summary>
/// The inputs of the ListApplicationAssignmentsForPrincipal operation.
/// </summary>
public sealed record ListApplicationAssignmentsForPrincipalOperationRequest
{
    public required XAmzTargetListApplicationAssignmentsForPrincipal XAmzTarget { get; init; }
}
