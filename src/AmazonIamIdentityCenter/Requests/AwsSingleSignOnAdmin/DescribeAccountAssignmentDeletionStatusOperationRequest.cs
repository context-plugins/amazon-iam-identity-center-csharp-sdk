using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the DescribeAccountAssignmentDeletionStatus operation.
/// </summary>
public sealed record DescribeAccountAssignmentDeletionStatusOperationRequest
{
    public required XAmzTargetDescribeAccountAssignmentDeletionStatus XAmzTarget { get; init; }
}
