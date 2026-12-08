using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.ApplicationApi;

/// <summary>
/// The inputs of the DeleteApplication operation.
/// </summary>
public sealed record DeleteApplicationOperationRequest
{
    public required XAmzTargetDeleteApplication XAmzTarget { get; init; }
}
