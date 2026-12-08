using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the ListAccountAssignmentsForPrincipal operation.
/// </summary>
public sealed record ListAccountAssignmentsForPrincipalOperationRequest
{
    public required XAmzTargetListAccountAssignmentsForPrincipal XAmzTarget { get; init; }
}
