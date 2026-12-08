using AmazonIamIdentityCenter.Models.Enums;

namespace AmazonIamIdentityCenter.Requests.Operations;

/// <summary>
/// The inputs of the ListApplicationProviders operation.
/// </summary>
public sealed record ListApplicationProvidersOperationRequest
{
    public required XAmzTargetListApplicationProviders XAmzTarget { get; init; }
}
