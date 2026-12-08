using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the DescribeAccountAssignmentCreationStatus operation.
/// </summary>
public sealed record DescribeAccountAssignmentCreationStatusOperationRequest
{
    public required XAmzTargetDescribeAccountAssignmentCreationStatus XAmzTarget { get; init; }
}
