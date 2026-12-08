using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the GetApplicationAssignmentConfiguration operation.
/// </summary>
public sealed record GetApplicationAssignmentConfigurationOperationRequest
{
    public required XAmzTargetGetApplicationAssignmentConfiguration XAmzTarget { get; init; }
}
