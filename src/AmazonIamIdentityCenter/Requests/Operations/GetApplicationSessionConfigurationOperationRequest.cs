using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the GetApplicationSessionConfiguration operation.
/// </summary>
public sealed record GetApplicationSessionConfigurationOperationRequest
{
    public required XAmzTargetGetApplicationSessionConfiguration XAmzTarget { get; init; }
}
