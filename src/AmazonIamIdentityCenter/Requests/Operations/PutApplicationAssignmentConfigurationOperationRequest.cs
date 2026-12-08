using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the PutApplicationAssignmentConfiguration operation.
/// </summary>
public sealed record PutApplicationAssignmentConfigurationOperationRequest
{
    public required XAmzTargetPutApplicationAssignmentConfiguration XAmzTarget { get; init; }
}
