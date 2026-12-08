using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.AwsSingleSignOnAdmin;

/// <summary>
/// The inputs of the ListAccountAssignmentCreationStatus operation.
/// </summary>
public sealed record ListAccountAssignmentCreationStatusOperationRequest
{
    public required XAmzTargetListAccountAssignmentCreationStatus XAmzTarget { get; init; }
}
