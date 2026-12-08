using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationAssignmentApi;

/// <summary>
/// The inputs of the DescribeApplicationAssignment operation.
/// </summary>
public sealed record DescribeApplicationAssignmentOperationRequest
{
    public required XAmzTargetDescribeApplicationAssignment XAmzTarget { get; init; }
}
