using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the ListAccountAssignmentDeletionStatus operation.
/// </summary>
public sealed record ListAccountAssignmentDeletionStatusOperationRequest
{
    public required XAmzTargetListAccountAssignmentDeletionStatus XAmzTarget { get; init; }
}
