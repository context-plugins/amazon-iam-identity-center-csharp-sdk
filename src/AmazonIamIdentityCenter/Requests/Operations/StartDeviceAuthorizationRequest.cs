using AmazonIamIdentityCenter.Models;

namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the StartDeviceAuthorization operation.
/// </summary>
public sealed record StartDeviceAuthorizationRequest
{
    public DeviceAuthorizationRequest? Body { get; init; }
}
