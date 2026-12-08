using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationAssignmentApi;

/// <summary>
/// The inputs of the DeleteApplicationAssignment operation.
/// </summary>
public sealed record DeleteApplicationAssignmentOperationRequest
{
    public required XAmzTargetDeleteApplicationAssignment XAmzTarget { get; init; }
}
