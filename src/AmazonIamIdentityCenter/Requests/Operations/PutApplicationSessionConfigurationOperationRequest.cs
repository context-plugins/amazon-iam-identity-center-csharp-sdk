using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the PutApplicationSessionConfiguration operation.
/// </summary>
public sealed record PutApplicationSessionConfigurationOperationRequest
{
    public required XAmzTargetPutApplicationSessionConfiguration XAmzTarget { get; init; }
}
